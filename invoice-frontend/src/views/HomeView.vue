<template>
  <div>
    <h2 class="fw-bold mb-4">🏠 Inicio</h2>

    <!-- Contadores -->
    <div class="row g-3 mb-4">
      <div class="col-md-4">
        <div class="card shadow-sm border-0" style="border-left: 4px solid #0d6efd !important">
          <div class="card-body d-flex align-items-center gap-3">
            <div class="bg-primary text-white rounded p-3 fs-4">👥</div>
            <div>
              <div class="text-muted small">Total Clientes</div>
              <div class="fw-bold fs-3">{{ totalCustomers }}</div>
            </div>
          </div>
        </div>
      </div>
      <div class="col-md-4">
        <div class="card shadow-sm border-0" style="border-left: 4px solid #198754 !important">
          <div class="card-body d-flex align-items-center gap-3">
            <div class="bg-success text-white rounded p-3 fs-4">📦</div>
            <div>
              <div class="text-muted small">Total Productos</div>
              <div class="fw-bold fs-3">{{ totalProducts }}</div>
            </div>
          </div>
        </div>
      </div>
      <div class="col-md-4">
        <div class="card shadow-sm border-0" style="border-left: 4px solid #d4a843 !important">
          <div class="card-body d-flex align-items-center gap-3">
            <div class="rounded p-3 fs-4" style="background-color:#d4a843; color:#fff">🧾</div>
            <div>
              <div class="text-muted small">Total Facturas</div>
              <div class="fw-bold fs-3">{{ totalInvoices }}</div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Ultimas facturas -->
    <div class="card shadow-sm">
      <div class="card-header bg-dark text-white fw-bold">
        🛒 Las últimas 10 Facturas
      </div>
      <div class="table-responsive">
        <table class="table table-hover mb-0">
          <thead class="table-secondary">
            <tr>
              <th>N° Factura</th>
              <th>Cliente</th>
              <th>Fecha</th>
              <th>Subtotal</th>
              <th>IVA</th>
              <th>Total</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="lastInvoices.length === 0">
              <td colspan="6" class="text-center text-muted py-4">No hay facturas aún</td>
            </tr>
            <tr v-for="i in lastInvoices" :key="i.id">
              <td><span class="badge" style="background-color:#5b8dd9; color:#fff">{{ i.invoiceNumber }}</span></td>
              <td>{{ i.customer.name }} {{ i.customer.lastName }}</td>
              <td>{{ formatDateTime(i.date) }}</td>
              <td>{{ formatMoney(i.subtotal) }}</td>
              <td>{{ formatMoney(i.ivaAmount) }}</td>
              <td class="fw-bold text-success">{{ formatMoney(i.total) }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'

function formatMoney(value) {
  return '$' + value.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function formatDateTime(dateStr) {
  const d = new Date(dateStr)
  return d.toLocaleDateString('es-EC') + ' ' +
    d.toLocaleTimeString('es-EC', { hour: '2-digit', minute: '2-digit', second: '2-digit', hour12: false })
}
import customerService from '../services/customerService'
import productService from '../services/productService'
import invoiceService from '../services/invoiceService'

const totalCustomers = ref(0)
const totalProducts = ref(0)
const totalInvoices = ref(0)
const lastInvoices = ref([])

onMounted(async () => {
  const [cr, pr, ir] = await Promise.all([
    customerService.getAll(),
    productService.getAll(),
    invoiceService.getAll()
  ])
  totalCustomers.value = cr.data.length
  totalProducts.value = pr.data.length
  totalInvoices.value = ir.data.length
  lastInvoices.value = ir.data.slice(0, 10)
})
</script>