<template>
  <div>
    <h2 class="fw-bold mb-4">🧾 Nueva Factura</h2>

    <!-- Cabecera factura -->
    <div class="card shadow-sm mb-3">
      <div class="card-body">
        <div class="d-flex justify-content-between mb-3">
          <div style="visibility:hidden" class="px-3 py-1 rounded fw-bold">
            Número de factura: {{ invoiceNumber }}
          </div>
          <div class="px-3 py-1 rounded fw-bold" style="background-color:#e8d5a3; color:#5a4a1e">
            Fecha: {{ today }}
          </div>
        </div>

        <!-- Datos cliente -->
        <div class="row g-2 align-items-center">
          <div class="col-md-5">
            <div class="row g-1">
              <div class="col-12 d-flex align-items-center gap-2">
                <label class="text-nowrap fw-semibold" style="width:80px">Id:</label>
                <input :value="selectedCustomer?.id || ''" class="form-control form-control-sm bg-light" readonly />
              </div>
              <div class="col-12 d-flex align-items-center gap-2">
                <label class="text-nowrap fw-semibold" style="width:80px">Nombre:</label>
                <input :value="selectedCustomer?.name || ''" class="form-control form-control-sm bg-light" readonly />
              </div>
              <div class="col-12 d-flex align-items-center gap-2">
                <label class="text-nowrap fw-semibold" style="width:80px">Apellido:</label>
                <input :value="selectedCustomer?.lastName || ''" class="form-control form-control-sm bg-light" readonly />
              </div>
            </div>
          </div>
          <div class="col-md-5">
            <div class="row g-1">
              <div class="col-12 d-flex align-items-center gap-2">
                <label class="text-nowrap fw-semibold" style="width:80px">Teléfono:</label>
                <input :value="selectedCustomer?.phone || ''" class="form-control form-control-sm bg-light" readonly />
              </div>
              <div class="col-12 d-flex align-items-center gap-2">
                <label class="text-nowrap fw-semibold" style="width:80px">Dirección:</label>
                <input :value="selectedCustomer?.address || ''" class="form-control form-control-sm bg-light" readonly />
              </div>
              <div class="col-12 d-flex align-items-center gap-2">
                <label class="text-nowrap fw-semibold" style="width:80px">Correo:</label>
                <input :value="selectedCustomer?.email || ''" class="form-control form-control-sm bg-light" readonly />
              </div>
            </div>
          </div>
          <div class="col-md-2 d-flex flex-column gap-2">
            <button class="btn btn-success btn-sm" @click="showCustomerModal = true">🔍 Buscar Cliente</button>
            <button class="btn btn-success btn-sm" @click="openProductModal">🔍 Buscar Producto</button>
          </div>
        </div>
      </div>
    </div>

    <!-- Tabla 1: Producto Seleccionado -->
    <div class="card shadow-sm mb-3">
      <div class="card-header bg-secondary text-white fw-bold">Producto Seleccionado</div>
      <div class="table-responsive">
        <table class="table table-bordered mb-0">
          <thead class="table-dark">
            <tr>
              <th class="text-start">Id</th>
              <th class="text-start">Nombre</th>
              <th class="text-end">Precio</th>
              <th class="text-end">Stock</th>
              <th class="text-end">Cantidad</th>
              <th class="text-center">Acción</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="!currentProduct">
              <td colspan="6" class="text-center text-muted py-3">Seleccione un producto</td>
            </tr>
            <tr v-else>
              <td class="text-end">{{ currentProduct.id }}</td>
              <td class="text-start">{{ currentProduct.name }}</td>
              <td class="text-end">{{ currentProduct.price.toFixed(2) }}</td>
              <td class="text-end">{{ currentProduct.stock }}</td>
              <td>
                <input v-model.number="currentQty" type="number" min="1"
                  :max="currentProduct.stock" class="form-control form-control-sm text-end"
                  @keypress="e => /[0-9]/.test(e.key) || e.preventDefault()" />
              </td>
              <td class="text-center">
                <button class="btn btn-sm btn-danger" @click="currentProduct = null">🗑️</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
      <div class="card-footer text-end">
        <button class="btn btn-success" @click="addToDetail" :disabled="!currentProduct">
          Agregar ➕
        </button>
      </div>
    </div>

    <!-- Tabla 2: Detalle Factura -->
    <div class="card shadow-sm mb-3">
      <div class="card-header bg-dark text-white fw-bold">Detalle de Factura</div>
      <div class="table-responsive">
        <table class="table table-bordered mb-0">
          <thead class="table-dark">
            <tr>
              <th class="text-start">Id</th>
              <th class="text-start">Nombre</th>
              <th class="text-end">Precio</th>
              <th class="text-end">Cantidad</th>
              <th class="text-end">Subtotal</th>
              <th class="text-center">Acción</th>
            </tr>
          </thead>
          <tbody>
            <tr v-if="details.length === 0">
              <td colspan="6" class="text-center text-muted py-3">No hay productos agregados</td>
            </tr>
            <tr v-for="(d, i) in details" :key="i" style="cursor:pointer"
              @click="selectFromDetail(d, i)">
              <td class="text-end">{{ d.productId }}</td>
              <td class="text-start">{{ d.name }}</td>
              <td class="text-end">{{ d.unitPrice.toFixed(2) }}</td>
              <td class="text-end">{{ d.quantity }}</td>
              <td class="text-end">{{ (d.unitPrice * d.quantity).toFixed(2) }}</td>
              <td class="text-center">
                <button class="btn btn-sm btn-danger" @click.stop="removeDetail(i)">🗑️</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Totales -->
      <div class="card-footer">
        <div class="row justify-content-end">
          <div class="col-md-4">
            <table class="table table-sm mb-2 table-borderless">
              <tr>
                <td class="text-end fw-semibold">Subtotal:</td>
                <td class="text-end">${{ subtotal.toFixed(2) }}</td>
              </tr>
              <tr>
                <td class="text-end fw-semibold">IVA ({{ ivaPercentage }}%):</td>
                <td class="text-end">${{ ivaAmount.toFixed(2) }}</td>
              </tr>
              <tr class="table-success">
                <td class="text-end fw-bold">TOTAL:</td>
                <td class="text-end fw-bold">${{ total.toFixed(2) }}</td>
              </tr>
            </table>

            <!-- Mensaje advertencia -->
            <div v-if="showWarning" class="alert alert-warning text-center fw-bold py-2 mb-2">
              {{ warningMsg }}
            </div>

            <div class="text-end">
              <div class="d-flex gap-2 justify-content-end">
                <button class="btn btn-outline-secondary btn-lg px-4" @click="limpiarFormulario">
                  🗑️ Limpiar
                </button>
                <button class="btn btn-success btn-lg px-5" @click="createInvoice">
                  🧾 Generar Factura
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal Clientes -->
    <div v-if="showCustomerModal" class="modal d-block" style="background:rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-lg">
        <div class="modal-content">
          <div class="modal-header bg-success text-white">
            <h5 class="modal-title">🔍 Buscar Cliente</h5>
            <button class="btn-close btn-close-white" @click="showCustomerModal = false"></button>
          </div>
          <div class="modal-body">
            <div class="d-flex gap-2 mb-3">
              <select v-model="customerSearchField" class="form-select" style="width:180px">
                <option value="id">ID</option>
                <option value="name">Nombre</option>
                <option value="lastName">Apellido</option>
                <option value="email">Email</option>
              </select>
              <input v-model="customerSearch" @input="filterCustomers" class="form-control"
                :placeholder="'Buscar por ' + { id: 'ID', name: 'Nombre', lastName: 'Apellido', email: 'Email' }[customerSearchField]"
                :maxlength="customerSearchField === 'id' ? 10 : 50"
                :type="customerSearchField === 'id' ? 'number' : 'text'"
                @keypress="e => {
                  if (customerSearchField === 'id' && !/[0-9]/.test(e.key)) e.preventDefault()
                  if (customerSearchField === 'id' && customerSearch.length >= 10) e.preventDefault()
                  if ((customerSearchField === 'name' || customerSearchField === 'lastName') && !/[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]/.test(e.key)) e.preventDefault()
                  if ((customerSearchField === 'name' || customerSearchField === 'lastName') && customerSearch.length >= 50) e.preventDefault()
                }" />
            </div>
            <table class="table table-hover table-bordered">
              <thead class="table-dark">
                <tr>
                  <th class="text-end">Id</th>
                  <th class="text-start">Nombre</th>
                  <th class="text-start">Apellido</th>
                  <th class="text-start">Teléfono</th>
                  <th class="text-start">Email</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="c in customersPaginated" :key="c.id"
                  @click="selectCustomer(c)" style="cursor:pointer">
                  <td class="text-end">{{ c.id }}</td>
                  <td class="text-start">{{ c.name }}</td>
                  <td class="text-start">{{ c.lastName }}</td>
                  <td class="text-start">{{ c.phone }}</td>
                  <td class="text-start">{{ c.email }}</td>
                </tr>
              </tbody>
            </table>
            <div class="d-flex justify-content-between align-items-center">
              <small class="text-muted">{{ customersFiltered.length }} clientes</small>
              <nav>
                <ul class="pagination pagination-sm mb-0">
                  <li class="page-item" :class="{ disabled: cPage === 1 }">
                    <button class="page-link" @click="cPage--">‹</button>
                  </li>
                  <li v-for="p in visibleCPages" :key="p" class="page-item" :class="{ active: p === cPage }">
                    <button class="page-link" @click="cPage = p">{{ p }}</button>
                  </li>
                  <li class="page-item" :class="{ disabled: cPage === cTotalPages }">
                    <button class="page-link" @click="cPage++">›</button>
                  </li>
                </ul>
              </nav>
              <select v-model="cPerPage" class="form-select form-select-sm" style="width:80px">
                <option :value="5">5</option>
                <option :value="10">10</option>
                <option :value="25">25</option>
                <option :value="50">50</option>
              </select>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal Productos -->
    <div v-if="showProductModal" class="modal d-block" style="background:rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-lg">
        <div class="modal-content">
          <div class="modal-header bg-success text-white">
            <h5 class="modal-title">🔍 Buscar Producto</h5>
            <button class="btn-close btn-close-white" @click="showProductModal = false"></button>
          </div>
          <div class="modal-body">
            <div class="d-flex gap-2 mb-3">
              <select v-model="productSearchField" class="form-select" style="width:180px">
                <option value="id">ID</option>
                <option value="name">Nombre</option>
                <option value="code">Código</option>
              </select>
              <input v-model="productSearch" @input="filterProducts" class="form-control"
                :placeholder="'Buscar por ' + { id: 'ID', name: 'Nombre', code: 'Código' }[productSearchField]"
                :maxlength="productSearchField === 'id' ? 10 : productSearchField === 'code' ? 10 : 50"
                :type="productSearchField === 'id' ? 'number' : 'text'"
                @keypress="e => {
                  if (productSearchField === 'id' && !/[0-9]/.test(e.key)) e.preventDefault()
                  if (productSearchField === 'id' && productSearch.length >= 10) e.preventDefault()
                  if (productSearchField === 'name' && !/[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]/.test(e.key)) e.preventDefault()
                  if (productSearchField === 'name' && productSearch.length >= 50) e.preventDefault()
                  if (productSearchField === 'code' && !/[a-zA-Z0-9]/.test(e.key)) e.preventDefault()
                  if (productSearchField === 'code' && productSearch.length >= 10) e.preventDefault()
                }" />
            </div>
            <table class="table table-hover table-bordered">
              <thead class="table-dark">
                <tr>
                  <th class="text-end">Id</th>
                  <th class="text-start">Código</th>
                  <th class="text-start">Nombre</th>
                  <th class="text-end">Precio</th>
                  <th class="text-end">Stock</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="p in productsPaginated" :key="p.id"
                  @click="p.stock > 0 ? selectProduct(p) : null"
                  :style="p.stock === 0 ? 'opacity:0.4;cursor:not-allowed' : 'cursor:pointer'">
                  <td class="text-end">{{ p.id }}</td>
                  <td class="text-start">{{ p.code }}</td>
                  <td class="text-start">{{ p.name }}</td>
                  <td class="text-end">${{ p.price.toFixed(2) }}</td>
                  <td class="text-end">{{ p.stock }}</td>
                </tr>
              </tbody>
            </table>
            <div class="d-flex justify-content-between align-items-center">
              <small class="text-muted">{{ productsFiltered.length }} productos</small>
              <nav>
                <ul class="pagination pagination-sm mb-0">
                  <li class="page-item" :class="{ disabled: pPage === 1 }">
                    <button class="page-link" @click="pPage--">‹</button>
                  </li>
                  <li v-for="p in visiblePPages" :key="p" class="page-item" :class="{ active: p === pPage }">
                    <button class="page-link" @click="pPage = p">{{ p }}</button>
                  </li>
                  <li class="page-item" :class="{ disabled: pPage === pTotalPages }">
                    <button class="page-link" @click="pPage++">›</button>
                  </li>
                </ul>
              </nav>
              <select v-model="pPerPage" class="form-select form-select-sm" style="width:80px">
                <option :value="5">5</option>
                <option :value="10">10</option>
                <option :value="25">25</option>
                <option :value="50">50</option>
              </select>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Modal confirmar eliminar -->
    <div v-if="showConfirmDelete" class="modal d-block" style="background:rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-sm modal-dialog-centered">
        <div class="modal-content">
          <div class="modal-header bg-danger text-white">
            <h6 class="modal-title fw-bold">⚠️ Confirmar eliminación</h6>
          </div>
          <div class="modal-body text-center">
            <p class="mb-0">¿Eliminar este producto del detalle?</p>
          </div>
          <div class="modal-footer justify-content-center">
            <button class="btn btn-danger px-4" @click="confirmDelete">Sí, eliminar</button>
            <button class="btn btn-secondary px-4" @click="showConfirmDelete = false">Cancelar</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import customerService from '../services/customerService'
import productService from '../services/productService'
import invoiceService from '../services/invoiceService'

function formatDateTime(dateStr) {
  const d = new Date(dateStr)
  return `${d.getDate()}/${d.getMonth()+1}/${d.getFullYear()} ${String(d.getHours()).padStart(2,'0')}:${String(d.getMinutes()).padStart(2,'0')}:${String(d.getSeconds()).padStart(2,'0')}` 
}

const router = useRouter()

const invoiceNumber = ref('------')
const now = ref(new Date())
let clockInterval = null
let stockInterval = null
const today = computed(() => {
  const d = now.value
  const fecha = `${d.getDate()}/${d.getMonth()+1}/${d.getFullYear()}` 
  const hora = `${String(d.getHours()).padStart(2,'0')}:${String(d.getMinutes()).padStart(2,'0')}:${String(d.getSeconds()).padStart(2,'0')}` 
  return `${fecha} ${hora}` 
})
onUnmounted(() => {
  clearInterval(clockInterval)
  clearInterval(stockInterval)
})
const IVA_PERCENTAGE = 15
const ivaPercentage = ref(IVA_PERCENTAGE)

const allCustomers = ref([])
const selectedCustomer = ref(null)
const showCustomerModal = ref(false)
const customerSearch = ref('')
const customerSearchField = ref('name')

function normalize(str) {
  return str.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase()
}
const cPage = ref(1)
const cPerPage = ref(5)

const allProducts = ref([])
const currentProduct = ref(null)
const currentQty = ref(1)
const showProductModal = ref(false)
const productSearch = ref('')
const productSearchField = ref('name')
const pPage = ref(1)
const pPerPage = ref(5)

const details = ref([])
let editDetailIndex = null

const showWarning = ref(false)
const warningMsg = ref('')
const showConfirmDelete = ref(false)
let pendingDeleteIndex = null

function limpiarFormulario() {
  selectedCustomer.value = null
  currentProduct.value = null
  currentQty.value = 1
  details.value = []
  editDetailIndex = null
}

async function openProductModal() {
  const pr = await productService.getAll()
  allProducts.value = pr.data
  showProductModal.value = true
}

function showAlert(msg) {
  warningMsg.value = msg
  showWarning.value = true
  setTimeout(() => showWarning.value = false, 3000)
}

onMounted(async () => {
  clockInterval = setInterval(() => { now.value = new Date() }, 1000)
  stockInterval = setInterval(async () => {
    const pr = await productService.getAll()
    allProducts.value = pr.data
  }, 5000)
  const [cr, pr] = await Promise.all([customerService.getAll(), productService.getAll()])
  allCustomers.value = cr.data
  allProducts.value = pr.data
  try {
    const inv = await invoiceService.getAll()
    invoiceNumber.value = String(inv.data.length + 1).padStart(6, '0')
  } catch {
    invoiceNumber.value = '000001'
  }
})

// Filtros clientes
const customersFiltered = computed(() => {
  if (!customerSearch.value.trim()) return allCustomers.value
  const t2 = normalize(customerSearch.value.trim())
  return allCustomers.value.filter(c => {
    const val = normalize(String(c[customerSearchField.value]))
    return customerSearchField.value === 'id' ? val === t2 : val.startsWith(t2)
  })
})
const cTotalPages = computed(() => Math.max(1, Math.ceil(customersFiltered.value.length / cPerPage.value)))
const visibleCPages = computed(() => {
  const pages = []
  const start = Math.max(1, cPage.value - 2)
  const end = Math.min(cTotalPages.value, cPage.value + 2)
  for (let i = start; i <= end; i++) pages.push(i)
  return pages
})
const customersPaginated = computed(() =>
  customersFiltered.value.slice((cPage.value - 1) * cPerPage.value, cPage.value * cPerPage.value)
)
function filterCustomers() { cPage.value = 1 }

// Filtros productos con stock descontado
const productsFiltered = computed(() => {
  const list = allProducts.value.map(p => {
    const inDetail = details.value.find(d => d.productId === p.id)
    return { ...p, stock: inDetail ? p.stock - inDetail.quantity : p.stock }
  })
  const available = list.filter(p => p.stock > 0)
  if (!productSearch.value.trim()) return available
  const t2 = normalize(productSearch.value.trim())
  return available.filter(p => {
    const val = normalize(String(p[productSearchField.value]))
    return productSearchField.value === 'id' ? Number(p.id) === Number(productSearch.value.trim()) : val.startsWith(t2)
  })
})
const pTotalPages = computed(() => Math.max(1, Math.ceil(productsFiltered.value.length / pPerPage.value)))
const visiblePPages = computed(() => {
  const pages = []
  const start = Math.max(1, pPage.value - 2)
  const end = Math.min(pTotalPages.value, pPage.value + 2)
  for (let i = start; i <= end; i++) pages.push(i)
  return pages
})
const productsPaginated = computed(() =>
  productsFiltered.value.slice((pPage.value - 1) * pPerPage.value, pPage.value * pPerPage.value)
)
function filterProducts() { pPage.value = 1 }

function selectCustomer(c) {
  selectedCustomer.value = c
  showCustomerModal.value = false
  customerSearch.value = ''
}

function selectProduct(p) {
  currentProduct.value = p
  currentQty.value = 1
  editDetailIndex = null
  showProductModal.value = false
  productSearch.value = ''
}

function addToDetail() {
  if (!currentProduct.value) return

  if (!currentQty.value || currentQty.value <= 0)
    return showAlert('⚠️ La cantidad debe ser mayor a 0')

  if (!Number.isInteger(currentQty.value))
    return showAlert('⚠️ La cantidad debe ser un número entero')

  if (currentQty.value > allProducts.value.find(p => p.id === currentProduct.value.id)?.stock ?? currentProduct.value.stock)
    return showAlert('⚠️ La cantidad supera el stock disponible (' + (allProducts.value.find(p => p.id === currentProduct.value.id)?.stock ?? currentProduct.value.stock) + ')')

  if (editDetailIndex !== null) {
    details.value[editDetailIndex].quantity = currentQty.value
    editDetailIndex = null
  } else {
    const exists = details.value.findIndex(d => d.productId === currentProduct.value.id)
    if (exists >= 0) {
      const newQty = details.value[exists].quantity + currentQty.value
      const originalStock = allProducts.value.find(p => p.id === currentProduct.value.id)?.stock ?? currentProduct.value.stock
      if (newQty > originalStock)
        return showAlert('⚠️ La cantidad total supera el stock disponible')
      details.value[exists].quantity = newQty
    } else {
      details.value.push({
        productId: currentProduct.value.id,
        name: currentProduct.value.name,
        unitPrice: currentProduct.value.price,
        stock: currentProduct.value.stock,
        quantity: currentQty.value
      })
    }
  }
  currentProduct.value = null
  currentQty.value = 1
}

function selectFromDetail(d, i) {
  currentProduct.value = {
    id: d.productId,
    name: d.name,
    price: d.unitPrice,
    stock: d.stock
  }
  currentQty.value = d.quantity
  editDetailIndex = i
}

function removeDetail(i) {
  pendingDeleteIndex = i
  showConfirmDelete.value = true
}

function confirmDelete() {
  const i = pendingDeleteIndex
  details.value.splice(i, 1)
  if (editDetailIndex === i) {
    currentProduct.value = null
    editDetailIndex = null
  }
  showConfirmDelete.value = false
  pendingDeleteIndex = null
}

const subtotal = computed(() => details.value.reduce((s, d) => s + d.unitPrice * d.quantity, 0))
const ivaAmount = computed(() => subtotal.value * (ivaPercentage.value / 100))
const total = computed(() => subtotal.value + ivaAmount.value)

function generatePDF(inv) {
  return import('jspdf').then(({ default: jsPDF }) => {
    return import('jspdf-autotable').then(({ default: autoTable }) => {
      const doc = new jsPDF()

      doc.setFillColor(240, 240, 240)
      doc.rect(10, 10, 190, 10, 'F')
      doc.setTextColor(0, 0, 0)
      doc.setFontSize(12)
      doc.setFont('helvetica', 'bold')
      doc.text(`Número de factura: ${inv.invoiceNumber}`, 14, 17)
      doc.text(`Fecha: ${formatDateTime(inv.date)}`, 150, 17)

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
    })
  })
}

async function createInvoice() {
  if (!selectedCustomer.value)
    return showAlert('⚠️ Ingrese datos del cliente')
  if (details.value.length === 0)
    return showAlert('⚠️ Debe agregar al menos un producto')
  if (ivaPercentage.value < 0 || ivaPercentage.value > 100)
    return showAlert('⚠️ El IVA debe estar entre 0 y 100')

  try {
    const result = await invoiceService.create({
      customerId: selectedCustomer.value.id,
      ivaPercentage: ivaPercentage.value,
      details: details.value.map(d => ({ productId: d.productId, quantity: d.quantity }))
    })
    showAlert('✅ Factura creada exitosamente')
    await generatePDF(result.data)
    setTimeout(() => router.push('/invoices'), 1500)
  } catch (e) {
    const msg = e.response?.data?.message || e.message
    showAlert('❌ Error: ' + msg)

    if (String(msg).toLowerCase().includes('stock insuficiente')) {
      try {
        const pr = await productService.getAll()
        allProducts.value = pr.data
        if (currentProduct.value) {
          const updated = pr.data.find(p => p.id === currentProduct.value.id)
          if (!updated || updated.stock <= 0) currentProduct.value = null
        }
      } catch { /* ignore refresh errors */ }
    }
  }
}
</script>