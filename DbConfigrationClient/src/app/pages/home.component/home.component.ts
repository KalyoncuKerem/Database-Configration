import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import {  } from '@angular/core';
import {ChangeDetectionStrategy, signal, ChangeDetectorRef} from '@angular/core';
import {MatFormFieldModule} from '@angular/material/form-field';
import {MatInputModule} from '@angular/material/input';
import {MatSelectModule} from '@angular/material/select';
import{MatCardModule} from '@angular/material/card';
import { ConStringService, CreateConStringRequestDto, CreateConStringResponseDto } from '../../services/con-string.service';  

@Component({
  selector: 'app-home.component',
  imports: [FormsModule,CommonModule,MatFormFieldModule,MatInputModule,MatSelectModule,MatCardModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
  standalone: true,
})
export class HomeComponent {
Name = '';
  serverName = '';
  catalog = '';
  idPart = '';
  dbPassword = '';
  connectionTimeout = 30;
  trustedConnection = true;
  multipleActiveResultSets = false;

  encryptedValue: string | null = null;
  loading = false;
  errorMessage: string | null = null;

  constructor(private conStringService: ConStringService, private cdr: ChangeDetectorRef) {}

  // Tek yerden dto oluşturmak için helper
  private buildRequest(): CreateConStringRequestDto {
    return {
      Name: this.Name,
      ServerName: this.serverName,
      Catalog: this.catalog,
      IdPart: this.idPart,
      Password: this.dbPassword,
      ConnectionTimeout: this.connectionTimeout,
      TrustedConnection: this.trustedConnection,
      MultipleActiveResultSets: this.multipleActiveResultSets,
    };
  }

  // save – DB'ye yazan endpoint (createConstring)
  onSubmit(): void {
    this.loading = true;
    this.errorMessage = null;

    const request = this.buildRequest();

    this.conStringService.createConstring(request).subscribe({
      next: (res: CreateConStringResponseDto) => {
        this.encryptedValue = res.EncryptedValue; // istersen burada da göster
        this.loading = false;
      },
      error: (err: any) => {
        this.loading = false;
        this.errorMessage =
          'Error occurred while saving connection string: ' +
          (err?.message || err?.error || '');
      }
    });
  }

  // preview – sadece şifreli stringi dönen endpoint
  onPreview(): void {
    this.loading = true;
    this.errorMessage = null;

    const request = this.buildRequest();

    this.conStringService.previewConstring(request).subscribe({
      next: (res: CreateConStringResponseDto) => {
      console.log('preview response', res);
      this.encryptedValue = (res as any).encryptedValue ?? (res as any).EncryptedValue ?? null;
      console.log('encryptedValue in component =>', this.encryptedValue);
      this.loading = false;

      this.cdr.markForCheck();

    },
      error: (err: any) => {
        this.loading = false;
        this.errorMessage =
          'Error occurred while previewing connection string: ' +
          (err?.message || err?.error || '');
      }
    });
  }

  copyEncrypted(): void {
    if (!this.encryptedValue) return;
    navigator.clipboard.writeText(this.encryptedValue);
  }
}


