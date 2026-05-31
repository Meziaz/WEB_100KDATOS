<template>
  <div class="d-flex" style="min-height:100vh">

    <!-- Sidebar -->
    <div class="sidebar bg-dark text-white d-flex flex-column" style="width:250px;min-height:100vh;position:fixed;left:0;top:0;z-index:100">
      <!-- Logo -->
      <div class="p-3 border-bottom border-secondary">
        <div class="d-flex align-items-center gap-2">
          <span style="font-size:1.8rem">🧾</span>
          <div>
            <div class="fw-bold fs-5">FacturaDEMO</div>
            <div class="fw-bold fs-5">Masaquiza</div>
          </div>
        </div>
        <small class="text-muted">Sistema de Facturación</small>
      </div>

      <!-- Nav -->
      <nav class="flex-grow-1 p-2 mt-2">
        <p class="text-uppercase text-muted small px-2 mb-1">Módulos</p>
        <router-link to="/" class="sidebar-link d-flex align-items-center gap-2 p-2 rounded mb-1 text-decoration-none text-white">
          🏠 <span>Inicio</span>
        </router-link>
        <router-link to="/invoices" class="sidebar-link d-flex align-items-center gap-2 p-2 rounded mb-1 text-decoration-none text-white">
          🧾 <span>Facturas</span>
        </router-link>
        <router-link to="/invoices/create" class="sidebar-link d-flex align-items-center gap-2 p-2 rounded mb-1 text-decoration-none text-white">
          ➕ <span>Nueva Factura</span>
        </router-link>
        <router-link to="/customers" class="sidebar-link d-flex align-items-center gap-2 p-2 rounded mb-1 text-decoration-none text-white">
          👥 <span>Clientes</span>
        </router-link>
        <router-link to="/products" class="sidebar-link d-flex align-items-center gap-2 p-2 rounded mb-1 text-decoration-none text-white">
          📦 <span>Productos</span>
        </router-link>
      </nav>

      <!-- Footer sidebar -->
      <div class="p-3 border-top border-secondary">
        <div class="d-flex align-items-center gap-2">
          <span>👤</span>
          <div>
            <div class="fw-bold small">Administrador</div>
            <div class="text-muted" style="font-size:0.75rem">admin@sistema.com</div>
          </div>
        </div>
      </div>
    </div>

    <!-- Contenido principal -->
    <div class="flex-grow-1" style="margin-left:250px">
      <!-- Header -->
      <div class="bg-white border-bottom px-4 py-3 d-flex align-items-center justify-content-between shadow-sm">
        <h6 class="mb-0 text-muted fw-semibold">{{ currentTitle }}</h6>
        <span class="badge bg-success">● En línea</span>
      </div>

      <!-- Vista -->
      <div class="p-4 bg-light" style="min-height:calc(100vh - 60px)">
        <router-view />
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const titles = {
  '/': 'Inicio',
  '/invoices': 'Facturas',
  '/invoices/create': 'Nueva Factura',
  '/customers': 'Clientes',
  '/products': 'Productos'
}
const currentTitle = computed(() => titles[route.path] || 'Sistema')
</script>

<style>
.sidebar-link:hover {
  background-color: rgba(255,255,255,0.1);
}
.router-link-active.sidebar-link {
  background-color: #0d6efd;
}
</style>