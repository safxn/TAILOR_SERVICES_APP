import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private http = inject(HttpClient);
  private baseUrl = 'https://localhost:44301/api/customers'; // your API port

  getGrid(request: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/grid`, request);
  }

  getById(id: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/${id}`);
  }

  create(dto: any): Observable<any> {
    return this.http.post(this.baseUrl, dto);
  }

  update(id: string, dto: any): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, dto);
  }

  delete(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`);
  }
}
