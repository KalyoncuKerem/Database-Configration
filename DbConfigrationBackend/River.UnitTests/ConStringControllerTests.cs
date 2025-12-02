using AutoMapper;
using Business.Abstract;
using Business.Concrete;
using Core.Contracts.Requests;
using Core.Contracts.Responses;
using Data.Entities;
using DataAccess.Contexts;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit.Abstractions;


namespace River.UnitTests

{
    public class ConStringControllerTests
    {
        private readonly ITestOutputHelper _output;   ///Xunit çıktı yakalamak için
        public ConStringControllerTests(ITestOutputHelper output)  ///Xunit ctordan injection
        {
            _output = output;
        }

        [Fact]
        public async Task CreateAsync_UnitTest_ShouldReturnOk()
        {//Arrange
            {
                // ---------- Arrange ----------
                var mapper = Mock.Of<IMapper>();   ///Mock AutoMapper

                IEncryptionService enc = new EncryptionManager();   ///Gerçek Encryption servisi



                var setMock = new Mock<DbSet<ConnectionString>>();  ///Mock DbSet
                ConnectionString? added = null;             ///gerçek db olmadığı için hata verir. Bu yüzden mockladık
                setMock.Setup(s => s.Add(It.IsAny<ConnectionString>()))
                       .Callback<ConnectionString>(e => added = e);

                var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .Options;

                /// AppDbContext mock 
                var dbMock = new Mock<AppDbContext>(options);
                ///Managerdaki db setini mockladığımız db seti ile değiştiriyoruz
                dbMock.Setup(d => d.ConnectionStrings).Returns(setMock.Object);
                ///SaveChangesAsync çağrıldığında 1 döndürerek başarılı kaydetmiş gibi davranıyoruz
                dbMock.Setup(d => d.SaveChangesAsync(It.IsAny<CancellationToken>()))
                      .ReturnsAsync(1);


                ///ConStringManager gerçek servisi, mock db ve gerçek enc ile
                var sut = new ConStringManager(dbMock.Object, mapper, enc);

                /// Elle DTO test verisini doğrudan burada yazıyoruz
                var dto = new CreateConStringRequestDto
                {
                    Name = "ProdConn",
                    ServerName = "localhost",
                    Catalog = "MainDb",
                    ConnectionTimeout = 30,
                    MultipleActiveResultSets = true,
                    TrustedConnection = true
                };

                // ---------- Act ----------
                var result = await sut.CreateAsync(dto);/// gerçek methodu çağırıyoruz


                // ---------- Plain Text Olarak Yazdırma ----------

                var buildMethod = typeof(ConStringManager)
                .GetMethod("Build", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

                if (buildMethod != null)
                {
                    var plain = buildMethod.Invoke(null, new object[] { dto })?.ToString();
                    _output.WriteLine("Plain (Unencrypted): " + plain);
                }

                // ---------- Assert ----------
                result.Should().NotBeNull();    ///Sonuç null olmamalı
                result.Name.Should().Be("ProdConn");  /// İsim doğru mu
                result.EncryptedValue.Should().NotBeNullOrWhiteSpace();   /// gerçek şifre üretilmiş olmalı

                // DB çağrıları yapıldı mı?
                setMock.Verify(s => s.Add(It.IsAny<ConnectionString>()), Times.Once);  /// Add metodu 1 kez çağrıldı mı
                dbMock.Verify(d => d.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);/// SaveChangesAsync metodu 1 kez çağrıldı mı

                // Eklenen entity’de de şifre olmalı
                added.Should().NotBeNull();
                added!.EncryptedValue.Should().NotBeNullOrWhiteSpace();

                // ÇIKTIYI gör: Test Explorer → Output sekmesi
                _output.WriteLine("Encrypted (DTO):  " + result.EncryptedValue);
                _output.WriteLine("Encrypted (Entity): " + added.EncryptedValue);

            }
        }       ///CreateAsync Unit Test

        [Fact]
        public async Task GetAllAsync_UnitTest_ShouldReturnOk()
        {
            {
                // ---------- Arrange ----------
                var options = new DbContextOptionsBuilder<AppDbContext>()   /// AppDb Context için options nesnesi oluşturuyoruz
                    .UseInMemoryDatabase(Guid.NewGuid().ToString()) /// InMemoryDatabase kullanıyoruz, her test için yeni db
                    .Options;

                var db = new AppDbContext(options);            ///AppDbContextin ctoruna options veriyoruz(AppDbContext parametresiz oluşturulamıyor)

                // Seed
                db.ConnectionStrings.AddRange(          ///InMemory db ye test verisi ekliyoruz
        new ConnectionString { Id = Guid.NewGuid(), Name = "Prod", EncryptedValue = "enc-1" },
        new ConnectionString { Id = Guid.NewGuid(), Name = "Test", EncryptedValue = "enc-2" }
                );
                await db.SaveChangesAsync();                       /// Değişiklikleri kaydet

                var mapperMock = new Mock<IMapper>();   /// Mock IMapper
                mapperMock
                    .Setup(m => m.Map<List<CreateConStringResponseDto>>(It.IsAny<List<ConnectionString>>()))
                    .Returns<List<ConnectionString>>(src => src.Select(e => new CreateConStringResponseDto
                    {
                        Id = e.Id,                      /// entity den dto ya dönüşüm
                        Name = e.Name,
                        EncryptedValue = e.EncryptedValue
                    }).ToList());                       /// Liste dönüşümü
                var enc = Mock.Of<IEncryptionService>();

                var sut = new ConStringManager(db, mapperMock.Object, enc);

                // ---------- Act ----------
                var result = await sut.GetAllAsync();       /// Gerçek methodu çağırıyoruz, db den verileri çeker

                // ---------- Assert ----------
                result.Should().NotBeNull();                /// Sonuç null olmamalı
                result.Should().HaveCount(2);               /// İki kayıt gelmeli
                result.Select(x => x.Name).Should().BeEquivalentTo(new[] { "Prod", "Test" });   /// İsimler doğru mu

                _output.WriteLine("Count: " + result.Count());          /// ÇIKTIYI gör: Test Explorer → Output sekmesi

            }
        }       ///GetAllAsync Unit Test

        [Fact]
        public async Task DeleteById_UnitTest_ShouldReturnOk() 
        {
            // ---------- Arrange ----------
            var options = new DbContextOptionsBuilder<AppDbContext>()                 // Context ayarlarını oluşturur.
                .UseInMemoryDatabase(Guid.NewGuid().ToString())                       // Her test için izole InMemory veritabanı kurar.
                .Options;                                                             // Options nesnesini hazırlar.

            using var db = new AppDbContext(options);                                 // InMemory provider’lı gerçek context örneği oluşturur.

            var id = Guid.NewGuid();                                                  // Testte kullanılacak sabit Id üretir.
            db.ConnectionStrings.Add(new ConnectionString                             // Seed: Silinecek kaydı veritabanına ekler.
            {
                Id = id,                                                              // Id’yi testte belirlediğimiz Guid yapar.
                Name = "ToDelete",                                                    // Örnek isim.
                EncryptedValue = "enc-123"                                            // Örnek şifreli değer.
            });
            await db.SaveChangesAsync();                                              // Seed’i kalıcı hale getirir (InMemory’de).

            var mapperMock = new Mock<IMapper>();                                     // AutoMapper için mock oluşturur.
            mapperMock
                .Setup(m => m.Map<CreateConStringResponseDto>(It.IsAny<ConnectionString>())) // Tekil entity -> DTO map’ini stub’lar.
                .Returns<ConnectionString>(e => new CreateConStringResponseDto        // Geri dönecek DTO’yu manuel üretir.
                {
                    Id = e.Id,                                                        // Entity Id’sini DTO’ya taşır.
                    Name = e.Name,                                                    // Entity Name’ini DTO’ya taşır.
                    EncryptedValue = e.EncryptedValue                                 // Entity EncryptedValue’sunu DTO’ya taşır.
                });

            var enc = Mock.Of<IEncryptionService>();                                  // Bu testte kullanılmadığından basit mock yeterlidir.

            var sut = new ConStringManager(db, mapperMock.Object, enc);               // SUT: Gerçek context + mock mapper + mock enc ile oluşturulur.

            // ---------- Act ----------
            var result = await sut.DeleteById(id);                               // Silme metodunu çağırır.

            // ---------- Assert ----------
            result.Should().NotBeNull();                                              // Dönen DTO null olmamalı.
            result!.Id.Should().Be(id);                                               // Dönen DTO’nun Id’si beklenen Id olmalı.

            var exists = await db.ConnectionStrings.AnyAsync(x => x.Id == id);        // Veritabanında kayıt kaldı mı kontrol eder.
            exists.Should().BeFalse();                                                // Kayıt artık bulunmamalı.

            _output.WriteLine($"Deleted Id: {result.Id}");                             // Test çıktısına bilgi yazar.
            _output.WriteLine($"Remaining count: {await db.ConnectionStrings.CountAsync()}"); // Kalan kayıt sayısını yazar.
        }       ///DeleteById Unit Test

        [Fact]
        public async Task GetByIdAsync_UnitTest_ShouldReturnOk() 
        {
            // ---------- Arrange ----------
            var options = new DbContextOptionsBuilder<AppDbContext>()                 /// Context yapılandırıcısı oluşturulur.
                .UseInMemoryDatabase(Guid.NewGuid().ToString())                       /// InMemory  benzersiz bir veritabanı kurulur.
                .Options;                                                             /// Oluşturulan yapılandırma options’a atanır

            using var db = new AppDbContext(options);                                 /// Bu options ile gerçek InMemory context örneği oluşturulur.

            var id = Guid.NewGuid();                                                  /// Testte kullanılacak benzersiz Id oluşturulur.
            db.ConnectionStrings.Add(new ConnectionString                            /// InMemory veritabanına test verisi eklenir.
            {
                Id = id,                                                              /// Bu Id üzerinden çağrı yapılacak.
                Name = "SingleConn",                                                  /// Örnek isim.
                EncryptedValue = "enc-xyz"                                            /// Örnek şifreli değer.
            });
            await db.SaveChangesAsync();                                              /// Veriyi kalıcı hale getirir (InMemory içinde).

            var mapperMock = new Mock<IMapper>();                                     /// AutoMapper için sahte nesne (mock) oluşturulur.
            mapperMock
                .Setup(m => m.Map<CreateConStringResponseDto>(It.IsAny<ConnectionString>())) /// Map çağrıldığında nasıl davranacağını tanımlar.
                .Returns<ConnectionString>(e => new CreateConStringResponseDto        /// Entity’yi DTO’ya dönüştüren sahte map işlemi.
                {
                    Id = e.Id,                                                        /// Entity.Id → DTO.Id
                    Name = e.Name,                                                    /// Entity.Name → DTO.Name
                    EncryptedValue = e.EncryptedValue                                 /// Entity.EncryptedValue → DTO.EncryptedValue
                });

            var enc = Mock.Of<IEncryptionService>();                                  /// Şifreleme servisi bu testte kullanılmadığı için basit mock oluşturulur.

            var sut = new ConStringManager(db, mapperMock.Object, enc);               /// SUT (System Under Test): gerçek context + mock mapper + mock enc ile servis oluşturulur.


            // ---------- Act ----------
            var result = await sut.GetByIdAsync(id);                                  /// Manager içindeki GetByIdAsync metodu çağrılır.


            // ---------- Assert ----------
            result.Should().NotBeNull();                                              /// Geri dönen DTO null olmamalı.
            result!.Id.Should().Be(id);                                               /// DTO’daki Id, aranan Id ile aynı olmalı.
            result.Name.Should().Be("SingleConn");                                    /// DTO’daki Name, testteki kayıttan gelmeli.

            _output.WriteLine($"Found Id: {result.Id}, Name: {result.Name}");         /// Test çıktısına bilgi yazdırılır.
        }     ///GetByIdAsync Unit Test
    }
}
