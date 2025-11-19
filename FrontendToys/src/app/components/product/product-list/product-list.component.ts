import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { ProductService } from '../../../services/product.service';
import { Product } from '../../../models/Product';
import { ConfirmModalComponent } from '../../modal/confirm-modal/confirm-modal.component';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ConfirmModalComponent],
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.css']
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  loading = false;

  confirmVisible = false;
  toDeleteId: number | null = null;

  constructor(private service: ProductService, private router: Router) {}

  ngOnInit(): void { this.load(); }

  load() {
    this.loading = true;
    this.service.getAll().subscribe({
      next: res => { this.products = res; this.loading = false; },
      error: err => { console.error(err); this.loading = false; }
    });
  }

  goCreate() { this.router.navigate(['/create']); }
  goEdit(id?: number) { if (id) this.router.navigate(['/edit', id]); }

  askDelete(id?: number) {
    this.toDeleteId = id ?? null;
    this.confirmVisible = true;
  }

  cancelDelete() {
    this.toDeleteId = null;
    this.confirmVisible = false;
  }

  confirmDelete() {
    if (!this.toDeleteId) return;
    this.service.delete(this.toDeleteId).subscribe({
      next: () => { this.confirmVisible = false; this.toDeleteId = null; this.load(); },
      error: err => { console.error(err); this.confirmVisible = false; }
    });
  }
}
