import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Product } from '../models/Product';
import { Observable } from 'rxjs';
import { environment } from '../Environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private api = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(this.api);
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.api}/${id}`);
  }

  create(formData: FormData) {
    return this.http.post(this.api, formData);
  }

  update(id: number, formData: FormData) {
    return this.http.put(`${this.api}/${id}`, formData);
  }

  delete(id: number) {
    return this.http.delete(`${this.api}/${id}`);
  }
}
