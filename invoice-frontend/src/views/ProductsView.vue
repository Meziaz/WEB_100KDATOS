<template>
  <div>
    <div class="d-flex justify-content-between align-items-center mb-4">
      <h2 class="fw-bold">📦 Productos</h2>
      <button class="btn btn-success" @click="showModal = true">+ Nuevo Producto</button>
    </div>
    <div class="d-flex gap-2 mb-3">
      <select v-model="searchField" class="form-select" style="width:180px">
        <option value="id">ID</option>
        <option value="name">Nombre</option>
        <option value="code">Código</option>
      </select>
      <input v-model="searchTerm" @input="onSearch" class="form-control"
        :maxlength="searchField === 'id' ? 10 : searchField === 'code' ? 10 : 50"
        :placeholder="'Buscar por ' + { id: 'ID', name: 'Nombre', code: 'Código' }[searchField]"
        :type="searchField === 'id' ? 'number' : 'text'"
        @keypress="e => {
          if (searchField === 'id' && !/[0-9]/.test(e.key)) e.preventDefault()
          if (searchField === 'id' && searchTerm.length >= 10) e.preventDefault()
          if (searchField === 'name' && !/[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]/.test(e.key)) e.preventDefault()
          if (searchField === 'code' && !/[a-zA-Z0-9]/.test(e.key)) e.preventDefault()
        }" />
    </div>
    <div class="card shadow-sm">
      <div class="table-responsive">
        <table class="table table-hover mb-0">
          <thead class="table-dark">
            <tr>
              <th class="text-end">ID</th>
              <th class="text-start">Código</th>
              <th class="text-start">Nombre</th>
              <th class="text-end">Precio</th>
              <th class="text-end">Stock</th>
              <th class="text-center">Acciones</th>
            </tr>
          </thead>
          <tbody>
          <tr v-for="p in paginated" :key="p.id">
  <td class="text-end">{{ p.id }}</td>
  <td class="text-start">{{ p.code }}</td>
  <td class="text-start">{{ p.name }}</td>
  <td class="text-end">{{ formatMoney(p.price) }}</td>
  <td class="text-end">
    <span :class="p.stock < 5 ? 'badge bg-danger' : 'badge bg-success'">
      {{ p.stock }}
    </span>
  </td>
  <td>
    <button class="btn btn-sm btn-outline-secondary me-1" @click="edit(p)">✏️</button>
    <button class="btn btn-sm btn-outline-danger" @click="remove(p.id)">🗑️</button>
  </td>
</tr>
          </tbody>
        </table>
      </div>

      <!-- Paginación -->
      <div class="d-flex justify-content-between align-items-center px-3 py-2 border-top">
        <small class="text-muted">
          Mostrando {{ from }}-{{ to }} de {{ totalCount }} productos
        </small>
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

    <!-- Modal -->
    <div v-if="showModal" class="modal d-block" style="background:rgba(0,0,0,0.5)">
      <div class="modal-dialog">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">{{ editing ? 'Editar' : 'Nuevo' }} Producto</h5>
            <button class="btn-close" @click="closeModal"></button>
          </div>
          <div class="modal-body">
            <div class="mb-2">
              <label class="form-label">Código</label>
              <input v-model="form.code" class="form-control"
                @keypress="e => /[a-zA-Z0-9]/.test(e.key) || e.preventDefault()"
                placeholder="Ej: P001" maxlength="10" />
            </div>
            <div class="mb-2">
              <label class="form-label">Nombre</label>
              <input
                :value="form.name"
                class="form-control"
                placeholder="Ej: Computadora Dell"
                maxlength="50"
                @keydown="e => {
                  if (e.key === ' ') {
                    const v = form.name
                    if (v.length === 0 || v.endsWith(' ')) { e.preventDefault() }
                  }
                }"
                @input="e => {
                  let v = e.target.value
                  v = v.replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑ0-9 ]/g, '')
                  v = v.replace(/^ +/, '')
                  v = v.replace(/ {2,}/g, ' ')
                  form.name = v
                  e.target.value = v
                }"
              />
            </div>
            <div class="mb-2">
              <label class="form-label">Precio</label>
              <input v-model="form.price" class="form-control"
                @keypress="e => {
  if (!/[0-9.]/.test(e.key)) { e.preventDefault(); return }
  const current = String(form.price) + e.key
  if (parseFloat(current) > 9999.99) e.preventDefault()
  if (e.key === '.' && String(form.price).includes('.')) e.preventDefault()
  const parts = String(form.price).split('.')
  if (parts[1] !== undefined && parts[1].length >= 2) e.preventDefault()
}"
                type="number" step="0.01" min="0.01" max="9999.99" placeholder="0.00" />
            </div>
            <div class="mb-2">
              <label class="form-label">Stock</label>
              <input v-model="form.stock" class="form-control"
                @keypress="e => {
  if (!/[0-9]/.test(e.key)) { e.preventDefault(); return }
  const current = String(form.stock) + e.key
  if (parseInt(current) > 9999) e.preventDefault()
}"
                type="number" min="0" max="9999" placeholder="0" />
            </div>
          </div>
          <div class="modal-footer">
            <button class="btn btn-secondary" @click="closeModal">Cancelar</button>
            <button class="btn btn-primary" @click="save">Guardar</button>
          </div>
        </div>
      </div>
    </div>

    <!-- Alerta -->
    <div v-if="showWarning" class="position-fixed top-50 start-50 translate-middle"
      style="z-index:9999; min-width:300px">
      <div :class="warningMsg.startsWith('✅') ? 'alert alert-success' : 'alert alert-warning'" 
  class="text-center fw-bold shadow">{{ warningMsg }}</div>
    </div>

    <!-- Modal confirmar eliminar -->
    <div v-if="showConfirmDelete" class="modal d-block" style="background:rgba(0,0,0,0.5)">
      <div class="modal-dialog modal-sm modal-dialog-centered">
        <div class="modal-content">
          <div class="modal-header bg-danger text-white">
            <h6 class="modal-title fw-bold">⚠️ Confirmar eliminación</h6>
          </div>
          <div class="modal-body text-center">
            <p class="mb-0">¿Eliminar este producto?</p>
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
import { ref, computed, onMounted, watch } from 'vue'
import productService from '../services/productService'

const products = ref([])
const totalCount = ref(0)
const showModal = ref(false)
const showWarning = ref(false)
const warningMsg = ref('')
const showConfirmDelete = ref(false)
const editing = ref(false)
const searchTerm = ref('')
const searchField = ref('name')
const form = ref({ code: '', name: '', price: 0, stock: 0, rowVersion: [] })
const page = ref(1)
const perPage = ref(10)
let editId = null
let pendingDeleteId = null

function showAlert(msg) {
  warningMsg.value = msg
  showWarning.value = true
  setTimeout(() => showWarning.value = false, 3000)
}

function formatMoney(value) {
  return '$' + value.toLocaleString('es-EC', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function normalize(str) {
  return str.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase()
}

onMounted(loadProducts)

async function loadProducts() {
  const res = await productService.getPaged(page.value, perPage.value)
  products.value = res.data.data || []
  totalCount.value = res.data.totalCount || 0
}

watch([page, perPage], loadProducts)

const filtered = computed(() => {
  if (!searchTerm.value.trim()) return products.value
  return products.value.filter(p => {
    const val = normalize(String(p[searchField.value] ?? ''))
    const t2 = normalize(searchTerm.value.trim())
    return searchField.value === 'id' ? val === t2 : val.startsWith(t2)
  })
})

const totalPages = computed(() => Math.ceil(totalCount.value / perPage.value))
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

function edit(p) {
  editing.value = true
  editId = p.id
  form.value = { code: p.code, name: p.name, price: p.price, stock: p.stock, rowVersion: p.rowVersion }
  showModal.value = true
}

async function save() {
  if (!form.value.code.trim())
    return showAlert('⚠️ El código es obligatorio')
  if (!/^[a-zA-Z0-9]{2,10}$/.test(form.value.code.trim()))
    return showAlert('⚠️ El código solo debe contener letras y números (mín. 2, máx. 10)')
  if (!form.value.name.trim())
    return showAlert('⚠️ El nombre es obligatorio')
  if (form.value.name.trim().length < 3)
    return showAlert('⚠️ El nombre debe tener mínimo 3 caracteres')
  if (form.value.name.trim().length > 50)
    return showAlert('⚠️ El nombre no puede tener más de 50 caracteres')
  if (!form.value.price || form.value.price <= 0)
    return showAlert('⚠️ El precio debe ser mayor a 0')
  if (form.value.price > 9999.99)
    return showAlert('⚠️ El precio no puede ser mayor a $9,999.99')
  if (form.value.stock === '' || form.value.stock < 0)
    return showAlert('⚠️ El stock debe ser mayor o igual a 0')
  if (form.value.stock > 9999)
    return showAlert('⚠️ El stock no puede ser mayor a 9999')

  form.value.code = form.value.code.trim().toUpperCase()
  form.value.name = form.value.name.trim().replace(/\s{2,}/g, ' ').toUpperCase()

  try {
    if (editing.value) {
      await productService.update(editId, form.value)
    } else {
      await productService.create(form.value)
    }
    closeModal()
    loadProducts()
    showAlert('✅ Producto guardado correctamente')
  } catch (e) {
    const msg = e.response?.data?.message || e.response?.data || e.message || 'Error al guardar'
    showAlert('❌ ' + msg)
    if (msg.includes('modificado por otro usuario')) {
      closeModal()
      await loadProducts()
    }
  }
}

async function remove(id) {
  pendingDeleteId = id
  showConfirmDelete.value = true
}

async function confirmDelete() {
  await productService.delete(pendingDeleteId)
  showConfirmDelete.value = false
  pendingDeleteId = null
  loadProducts()
}

function closeModal() {
  showModal.value = false
  editing.value = false
  editId = null
  form.value = { code: '', name: '', price: 0, stock: 0, rowVersion: [] }
}
</script>