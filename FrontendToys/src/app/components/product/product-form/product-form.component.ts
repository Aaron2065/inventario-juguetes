import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { Router, ActivatedRoute, RouterModule } from '@angular/router';
import { ProductService } from '../../../services/product.service';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './product-form.component.html',
  styleUrls: ['./product-form.component.css']
})
export class ProductFormComponent implements OnInit {

  form!: FormGroup;   // ⬅️ Declarada pero NO inicializada aquí

  isEdit = false;
  idToEdit?: number;
  previewImage: string | null = null;
  file?: File;

  constructor(
    private fb: FormBuilder,
    private service: ProductService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    // ⬅️ Aquí SÍ se puede inicializar, FB ya está inyectado
    this.form = this.fb.group({
      Nombre: ['', [Validators.required, Validators.maxLength(50)]],
      Descripcion: ['', [Validators.maxLength(100)]],
      RestriccionEdad: [null, [Validators.min(0), Validators.max(100)]],
      Compania: ['', [Validators.required, Validators.maxLength(50)]],
      Precio: [1, [Validators.required, Validators.min(1), Validators.max(1000)]],
      ImagenArchivo: [null]
    });
  }

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit = true;
      this.idToEdit = Number(id);
      this.loadProduct(this.idToEdit);
    }
  }

  loadProduct(id: number) {
    this.service.getById(id).subscribe({
      next: p => {
        this.form.patchValue({
          Nombre: p.nombre,
          Descripcion: p.descripcion ?? '',
          RestriccionEdad: p.restriccionEdad ?? null,
          Compania: p.compania,
          Precio: p.precio
        });

        this.previewImage = p.imagen
          ? `data:image/png;base64,${p.imagen}`
          : null;
      },
      error: err => console.error(err)
    });
  }

  onFileChange(event: Event) {
    const input = event.target as HTMLInputElement;
    const f = input.files && input.files[0];

    if (f) {
      this.file = f;

      const reader = new FileReader();
      reader.onload = () => {
        this.previewImage = reader.result as string;
      };
      reader.readAsDataURL(f);

      this.form.patchValue({ ImagenArchivo: f });
    }
  }

  buildFormData(): FormData {
    const fd = new FormData();

    fd.append('Nombre', this.form.get('Nombre')?.value ?? '');
    fd.append('Descripcion', this.form.get('Descripcion')?.value ?? '');

    const edad = this.form.get('RestriccionEdad')?.value;
    if (edad !== null && edad !== undefined) {
      fd.append('RestriccionEdad', edad.toString());
    }

    fd.append('Compania', this.form.get('Compania')?.value ?? '');
    fd.append('Precio', String(this.form.get('Precio')?.value ?? 0));

    if (this.file) {
      fd.append('ImagenArchivo', this.file, this.file.name);
    } else if (this.previewImage) {
      const base64 = this.previewImage.includes(',')
        ? this.previewImage.split(',')[1]
        : this.previewImage;

      fd.append('Imagen', base64);
    }

    return fd;
  }

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const fd = this.buildFormData();

    if (this.isEdit && this.idToEdit) {
      this.service.update(this.idToEdit, fd).subscribe({
        next: () => this.router.navigate(['/']),
        error: err => console.error(err)
      });
    } else {
      this.service.create(fd).subscribe({
        next: () => this.router.navigate(['/']),
        error: err => console.error(err)
      });
    }
  }

  cancel() {
    this.router.navigate(['/']);
  }

  // Getters para validaciones en HTML
  get f() {
    return this.form.controls;
  }
}
