<template>
  <div>
    <div class="d-flex justify-content-between align-items-center mb-4">
      <h2 class="fw-bold">🧾 Facturas</h2>
      <router-link to="/invoices/create" class="btn btn-primary">+ Nueva Factura</router-link>
    </div>

    <!-- Buscador -->
    <div class="d-flex gap-2 mb-3">
      <select v-model="searchField" class="form-select" style="width:180px">
        <option value="invoiceNumber">N° Factura</option>
        <option value="name">Nombre</option>
        <option value="lastName">Apellido</option>
      </select>
      <input v-model="searchTerm" @input="onSearch" class="form-control"
        :maxlength="searchField === 'invoiceNumber' ? 6 : 50"
        :placeholder="'Buscar por ' + { invoiceNumber: 'N° Factura', name: 'Nombre', lastName: 'Apellido' }[searchField]"
        :type="searchField === 'invoiceNumber' ? 'number' : 'text'"
        @keypress="e => {
          if (searchField === 'invoiceNumber' && !/[0-9]/.test(e.key)) e.preventDefault()
          if (searchField === 'invoiceNumber' && searchTerm.length >= 6) e.preventDefault()
          if ((searchField === 'name' || searchField === 'lastName') && !/[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]/.test(e.key)) e.preventDefault()
          if ((searchField === 'name' || searchField === 'lastName') && searchTerm.length >= 50) e.preventDefault()
        }" />
    </div>

    <div class="card shadow-sm">
      <div class="table-responsive">
        <table class="table table-hover mb-0">
          <thead class="table-dark">
            <tr>
              <th class="text-start">N° Factura</th>
              <th class="text-start">Cliente</th>
              <th class="text-start">Fecha</th>
              <th class="text-end">Subtotal</th>
              <th class="text-end">IVA</th>
              <th class="text-end">Total</th>
              <th class="text-center">Acciones</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="i in paginated" :key="i.id">
              <td class="text-start"><span class="badge" style="background-color:#5b8dd9; color:#fff">{{ i.invoiceNumber }}</span></td>
              <td class="text-start">{{ i.customer.name }} {{ i.customer.lastName }}</td>
              <td class="text-start">{{ formatDateTime(i.date) }}</td>
              <td class="text-end">{{ formatMoney(i.subtotal) }}</td>
              <td class="text-end">{{ formatMoney(i.ivaAmount) }}</td>
              <td class="text-end fw-bold text-success">{{ formatMoney(i.total) }}</td>
              <td class="d-flex gap-1">
                <button class="btn btn-sm btn-outline-secondary" @click="openDetail(i)" title="Ver detalle">
                  <i class="bi bi-eye-fill"></i>
                </button>
                <button class="btn btn-sm btn-outline-secondary" @click="generatePDF(i)" title="Imprimir PDF">
                  <i class="bi bi-printer-fill"></i>
                </button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Paginación -->
      <div class="d-flex justify-content-between align-items-center px-3 py-2 border-top">
        <small class="text-muted">Mostrando {{ from }}-{{ to }} de {{ totalCount }} facturas</small>
        <nav>
          <ul class="pagination pagination-sm mb-0">
            <li class="page-item" :class="{ disabled: page === 1 }">
              <button class="page-link" @click="page--">‹</button>
            </li>
            <li v-for="p in visiblePages" :key="p" class="page-item" :class="{ active: p === page }">
              <button class="page-link" @click="page = p">{{ p }}</button>
            </li>
            <li class="page-item" :class="{ disabled: page === totalPages }">
              <button class="page-link" @click="page++">›</button>
            </li>
          </ul>
        </nav>
        <select v-model="perPage" class="form-select form-select-sm" style="width:80px">
          <option :value="5">5</option>
          <option :value="10">10</option>
          <option :value="25">25</option>
          <option :value="50">50</option>
        </select>
      </div>
    </div>

    <!-- Modal detalle -->
    <div v-if="selected" class="modal d-block" style="background:rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-lg">
        <div class="modal-content">
          <div class="modal-header py-2" style="background-color:#e8d5a3">
            <span class="fw-bold">Número de factura: {{ selected.invoiceNumber }}</span>
            <span class="ms-auto fw-bold">Fecha: {{ formatDateTime(selected.date) }}</span>
            <button class="btn-close ms-3" @click="selected = null"></button>
          </div>
          <div class="modal-body p-3">

            <!-- Datos cliente -->
            <div class="row g-1 mb-3">
              <div class="col-md-6">
                <div class="d-flex align-items-center gap-2 mb-1">
                  <label class="fw-semibold text-nowrap" style="width:85px">Id:</label>
                  <input :value="selected.customer.id" class="form-control form-control-sm bg-light" readonly />
                </div>
                <div class="d-flex align-items-center gap-2 mb-1">
                  <label class="fw-semibold text-nowrap" style="width:85px">Nombre:</label>
                  <input :value="selected.customer.name" class="form-control form-control-sm bg-light" readonly />
                </div>
                <div class="d-flex align-items-center gap-2">
                  <label class="fw-semibold text-nowrap" style="width:85px">Apellido:</label>
                  <input :value="selected.customer.lastName" class="form-control form-control-sm bg-light" readonly />
                </div>
              </div>
              <div class="col-md-6">
                <div class="d-flex align-items-center gap-2 mb-1">
                  <label class="fw-semibold text-nowrap" style="width:90px">Teléfono:</label>
                  <input :value="selected.customer.phone" class="form-control form-control-sm bg-light" readonly />
                </div>
                <div class="d-flex align-items-center gap-2 mb-1">
                  <label class="fw-semibold text-nowrap" style="width:90px">Dirección:</label>
                  <input :value="selected.customer.address" class="form-control form-control-sm bg-light" readonly />
                </div>
                <div class="d-flex align-items-center gap-2">
                  <label class="fw-semibold text-nowrap" style="width:90px">Correo:</label>
                  <input :value="selected.customer.email" class="form-control form-control-sm bg-light" readonly />
                </div>
              </div>
            </div>

            <!-- Tabla detalle -->
            <table class="table table-bordered table-sm">
              <thead class="table-secondary">
                <tr>
                  <th class="text-end">Id</th>
                  <th class="text-start">Nombre</th>
                  <th class="text-end">Precio</th>
                  <th class="text-end">Cantidad</th>
                  <th class="text-end">Subtotal</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="d in selected.details" :key="d.productId" style="background:#ffe0cc">
                  <td class="text-end" style="width:50px">{{ d.productId }}</td>
                  <td class="text-start">{{ d.productName }}</td>
                  <td class="text-end" style="width:110px">{{ formatMoney(d.unitPrice) }}</td>
                  <td class="text-end" style="width:80px">{{ d.quantity }}</td>
                  <td class="text-end" style="width:120px">{{ formatMoney(d.subtotal) }}</td>
                </tr>
              </tbody>
            </table>

            <!-- Totales -->
            <div class="row justify-content-end">
              <div class="col-md-5">
                <table class="table table-sm table-bordered">
                  <tr>
                    <td class="text-end fw-semibold">Subtotal:</td>
                    <td class="text-end">{{ formatMoney(selected.subtotal) }}</td>
                  </tr>
                  <tr>
                    <td class="text-end fw-semibold">Iva:</td>
                    <td class="text-end">{{ formatMoney(selected.ivaAmount) }}</td>
                  </tr>
                  <tr>
                    <td class="text-end fw-bold">Total:</td>
                    <td class="text-end fw-bold bg-warning">{{ formatMoney(selected.total) }}</td>
                  </tr>
                </table>
                <div class="text-end">
                  <button class="btn btn-outline-secondary fw-bold px-4" @click="generatePDF(selected)" title="Imprimir PDF">
                    <i class="bi bi-printer"></i> Mostrar (PDF)
                  </button>
                </div>
              </div>
            </div>

          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue'
import jsPDF from 'jspdf'
import autoTable from 'jspdf-autotable'
import invoiceService from '../services/invoiceService'

function formatMoney(value) {
  return '$' + value.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function formatDateTime(dateStr) {
  const d = new Date(dateStr)
  return d.toLocaleDateString('es-EC') + ' ' +
    d.toLocaleTimeString('es-EC', { hour: '2-digit', minute: '2-digit', second: '2-digit', hour12: false })
}

const invoices = ref([])
const totalCount = ref(0)
const selected = ref(null)
const page = ref(1)
const perPage = ref(10)
const searchTerm = ref('')
const searchField = ref('name')

function normalize(str) {
  return str.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase()
}

onMounted(loadInvoices)

async function loadInvoices() {
  const res = await invoiceService.getPaged(page.value, perPage.value)
  invoices.value = res.data.data || []
  totalCount.value = res.data.totalCount || 0
}

watch([page, perPage], loadInvoices)

const filtered = computed(() => {
  if (!searchTerm.value.trim()) return invoices.value
  const t2 = normalize(searchTerm.value.trim())
  return invoices.value.filter(i => {
    if (searchField.value === 'invoiceNumber') return i.invoiceNumber === searchTerm.value.trim().padStart(6, '0')
    if (searchField.value === 'name') return normalize(i.customer.name).startsWith(t2)
    if (searchField.value === 'lastName') return normalize(i.customer.lastName).startsWith(t2)
    return true
  })
})

const totalPages = computed(() => Math.max(1, Math.ceil(totalCount.value / perPage.value)))
const visiblePages = computed(() => {
  const pages = []
  const start = Math.max(1, page.value - 2)
  const end = Math.min(totalPages.value, page.value + 2)
  for (let i = start; i <= end; i++) pages.push(i)
  return pages
})
const from = computed(() => totalCount.value === 0 ? 0 : (page.value - 1) * perPage.value + 1)
const to = computed(() => Math.min(page.value * perPage.value, totalCount.value))
const paginated = computed(() => filtered.value)

function onSearch() { page.value = 1 }

function openDetail(i) {
  selected.value = i
}

async function remove(id) {
  if (confirm('¿Eliminar factura?')) {
    await invoiceService.delete(id)
    loadInvoices()
  }
}

function generatePDF(inv) {
  const doc = new jsPDF()

  doc.setFillColor(240, 240, 240)
  doc.rect(10, 10, 190, 10, 'F')
  doc.setTextColor(0, 0, 0)
  doc.setFontSize(12)
  doc.setFont('helvetica', 'bold')
  doc.text(`Número de factura: ${inv.invoiceNumber}`, 14, 17)
  doc.text(`Fecha: ${formatDateTime(inv.date)}`, 150, 17)
  doc.setTextColor(0, 0, 0)

  doc.setFontSize(10)
  doc.setFont('helvetica', 'normal')
  doc.text(`Id: ${inv.customer.id}`, 14, 28)
  doc.text(`Teléfono: ${inv.customer.phone}`, 100, 28)
  doc.text(`Nombre: ${inv.customer.name}`, 14, 34)
  doc.text(`Dirección: ${inv.customer.address}`, 100, 34)
  doc.text(`Apellido: ${inv.customer.lastName}`, 14, 40)
  doc.text(`Correo: ${inv.customer.email}`, 100, 40)

  autoTable(doc, {
    startY: 48,
    margin: { left: 10, right: 10 },
    tableWidth: 190,
    head: [['Id', 'Nombre', 'Precio', 'Cantidad', 'Subtotal']],
    body: inv.details.map(d => [
      d.productId,
      d.productName,
      `$${d.unitPrice.toFixed(2)}`,
      d.quantity,
      `$${d.subtotal.toFixed(2)}`
    ]),
    bodyStyles: { fillColor: [245, 245, 245] },
    alternateRowStyles: { fillColor: [255, 255, 255] },
    columnStyles: {
      0: { halign: 'right', cellWidth: 15 },
      1: { halign: 'left' },
      2: { halign: 'right', cellWidth: 35 },
      3: { halign: 'right', cellWidth: 25 },
      4: { halign: 'right', cellWidth: 40 }
    },
    headStyles: {
      fillColor: [108, 117, 125],
      halign: 'right'
    },
    didParseCell: (data) => {
      if (data.column.index === 1) data.cell.styles.halign = 'left'
    }
  })

  const finalY = doc.lastAutoTable.finalY + 5
  doc.setFont('helvetica', 'normal')
  doc.text(`Subtotal:`, 130, finalY)
  doc.text(`$${inv.subtotal.toFixed(2)}`, 200, finalY, { align: 'right' })
  doc.text(`IVA (${inv.ivaPercentage}%):`, 130, finalY + 7)
  doc.text(`$${inv.ivaAmount.toFixed(2)}`, 200, finalY + 7, { align: 'right' })
  doc.setFillColor(220, 220, 220)
  doc.rect(128, finalY + 10, 72, 9, 'F')
  doc.setFont('helvetica', 'bold')
  doc.text(`Total:`, 130, finalY + 17)
  doc.text(`$${inv.total.toFixed(2)}`, 200, finalY + 17, { align: 'right' })

  doc.save(`factura_${inv.invoiceNumber}.pdf`)
}
</script>