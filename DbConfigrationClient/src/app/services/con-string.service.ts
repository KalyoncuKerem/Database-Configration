import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';


export interface CreateConStringRequestDto{

  Name : string;
  ServerName : string;
  Catalog: string;
  IdPart: string;
  Password: string;
  ConnectionTimeout: number;
  MultipleActiveResultSets: boolean;
  TrustedConnection: boolean;
}

export interface CreateConStringResponseDto{
  Id: string;
  Name : string;
  EncryptedValue : string;
}


@Injectable({
  providedIn: 'root',
})
export class ConStringService {


  private apiUrl = 'https://localhost:7210/api/ConString'; // API URL'si

  constructor(private http: HttpClient) {}
  
  createConstring(dto: CreateConStringRequestDto): Observable<CreateConStringResponseDto> {
    return this.http.post<CreateConStringResponseDto>(`${this.apiUrl}/CreateConString`, dto);
  }

  getAllConStrings(): Observable<CreateConStringResponseDto[]> {
    return this.http.get<CreateConStringResponseDto[]>(`${this.apiUrl}/GetAllConStrings`);
  }

  getConStringById(id: string): Observable<CreateConStringResponseDto> {
    return this.http.get<CreateConStringResponseDto>(`${this.apiUrl}/GetConStringById/${id}`);
  }
    // Yeni previewConstring metodu Test için
  previewConstring(dto: CreateConStringRequestDto): Observable<CreateConStringResponseDto> {
    return this.http.post<CreateConStringResponseDto>(`${this.apiUrl}/PreviewConstring`, dto);
  }

  
}

export interface CreateConStringResponseDto {
    id: string;
    name: string
    encryptedValue: string;
  }
