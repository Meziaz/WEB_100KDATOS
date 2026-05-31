<template>
  <div>
    <div class="d-flex justify-content-between align-items-center mb-4">
      <h2 class="fw-bold">👥 Clientes</h2>
      <button class="btn btn-success" @click="showModal = true">+ Nuevo Cliente</button>
    </div>
    <div class="d-flex gap-2 mb-3">
      <select v-model="searchField" class="form-select" style="width:180px">
        <option value="id">ID</option>
        <option value="name">Nombre</option>
        <option value="lastName">Apellido</option>
        <option value="email">Email</option>
      </select>
      <input v-model="searchTerm" @input="onSearch" class="form-control"
  :maxlength="searchField === 'id' ? 10 : searchField === 'email' ? 50 : 50"
        :placeholder="'Buscar por ' + { id: 'ID', name: 'Nombre', lastName: 'Apellido', email: 'Email' }[searchField]"
        :type="searchField === 'id' ? 'number' : 'text'"
        @keypress="e => {
          if (searchField === 'id' && !/[0-9]/.test(e.key)) e.preventDefault()
          if (searchField === 'id' && searchTerm.length >= 10) e.preventDefault()
          if ((searchField === 'name' || searchField === 'lastName') && !/[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]/.test(e.key)) e.preventDefault()
        }" />
    </div>
    <div class="card shadow-sm">
      <div class="table-responsive">
        <table class="table table-hover mb-0">
          <thead class="table-dark">
            <tr>
              <th>ID</th>
              <th>Nombre</th>
              <th>Apellido</th>
              <th>Teléfono</th>
              <th>Dirección</th>
              <th>Email</th>
              <th>Acciones</th>
            </tr>
          </thead>
          <tbody>
        <tr v-for="c in paginated" :key="c.id">
  <td class="text-end">{{ c.id }}</td>
  <td class="text-start">{{ c.name }}</td>
  <td class="text-start">{{ c.lastName }}</td>
  <td class="text-start">{{ c.phone }}</td>
  <td class="text-start">{{ c.address }}</td>
  <td class="text-start">{{ c.email }}</td>
  <td>
    <button class="btn btn-sm btn-outline-secondary me-1" @click="edit(c)">✏️</button>
    <button class="btn btn-sm btn-outline-danger" @click="remove(c.id)">🗑️</button>
  </td>
</tr>
          </tbody>
        </table>
      </div>

      <!-- Paginación -->
      <div class="d-flex justify-content-between align-items-center px-3 py-2 border-top">
        <small class="text-muted">
          Mostrando {{ from }}-{{ to }} de {{ totalCount }} clientes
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
            <h5 class="modal-title">{{ editing ? 'Editar' : 'Nuevo' }} Cliente</h5>
            <button class="btn-close" @click="closeModal"></button>
          </div>
          <div class="modal-body">
            <div class="mb-2">
              <label class="form-label">Nombre</label>
              <input :value="form.name" class="form-control"
                placeholder="Solo letras" maxlength="50"
                @keydown="e => {
                  if (e.key === ' ' && (form.name.length === 0 || form.name.endsWith(' '))) e.preventDefault()
                }"
                @input="e => {
                  let v = e.target.value
                  v = v.replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑ ]/g, '')
                  v = v.replace(/^ +/, '')
                  v = v.replace(/ {2,}/g, ' ')
                  form.name = v
                  e.target.value = v
                }" />
            </div>
            <div class="mb-2">
              <label class="form-label">Apellido</label>
              <input :value="form.lastName" class="form-control"
                placeholder="Solo letras" maxlength="50"
                @keydown="e => {
                  if (e.key === ' ' && (form.lastName.length === 0 || form.lastName.endsWith(' '))) e.preventDefault()
                }"
                @input="e => {
                  let v = e.target.value
                  v = v.replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑ ]/g, '')
                  v = v.replace(/^ +/, '')
                  v = v.replace(/ {2,}/g, ' ')
                  form.lastName = v
                  e.target.value = v
                }" />
            </div>
            <div class="mb-2">
              <label class="form-label">Teléfono</label>
              <input v-model="form.phone" class="form-control"
                @keypress="e => /[0-9]/.test(e.key) || e.preventDefault()"
                placeholder="09XXXXXXXX" maxlength="10" />
            </div>
            <div class="mb-2">
              <label class="form-label">Dirección</label>
              <input :value="form.address" class="form-control"
                placeholder="Ej: Av. Principal 123" maxlength="80"
                @keydown="e => {
                  if (e.key === ' ' && (form.address.length === 0 || form.address.endsWith(' '))) e.preventDefault()
                }"
                @input="e => {
                  let v = e.target.value
                  v = v.replace(/[^a-zA-ZáéíóúÁÉÍÓÚñÑ0-9 .,#-]/g, '')
                  v = v.replace(/^ +/, '')
                  v = v.replace(/ {2,}/g, ' ')
                  form.address = v
                  e.target.value = v
                }" />
            </div>
            <div class="mb-2">
              <label class="form-label">Email</label>
              <input :value="form.email" class="form-control"
                type="email" placeholder="ejemplo@gmail.com" maxlength="50"
                @keydown="e => {
                  if (e.key === ' ' && (form.email.length === 0 || form.email.endsWith(' '))) e.preventDefault()
                }"
                @input="e => {
                  let v = e.target.value
                  v = v.replace(/[^a-zA-Z0-9.@_-]/g, '')
                  v = v.replace(/^ +/, '')
                  v = v.replace(/ {2,}/g, ' ')
                  form.email = v
                  e.target.value = v
                }" />
            </div>
            <div v-if="showWarning" class="position-fixed top-50 start-50 translate-middle"
              style="z-index:9999; min-width:300px">
              <div :class="warningMsg.startsWith('✅') ? 'alert alert-success' : 'alert alert-warning'" 
  class="text-center fw-bold shadow">{{ warningMsg }}</div>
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
            <p class="mb-0">¿Eliminar este cliente?</p>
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
import customerService from '../services/customerService'

const customers = ref([])
const totalCount = ref(0)
const showModal = ref(false)
const showWarning = ref(false)
const warningMsg = ref('')
const showConfirmDelete = ref(false)
const editing = ref(false)
const searchTerm = ref('')
const searchField = ref('name')
const form = ref({ name: '', lastName: '', email: '', phone: '', address: '', rowVersion: '' })
const page = ref(1)
const perPage = ref(10)
let editId = null
let pendingDeleteId = null

function showAlert(msg) {
  warningMsg.value = msg
  showWarning.value = true
  setTimeout(() => showWarning.value = false, 3000)
}

function normalize(str) {
  return str.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase()
}

onMounted(loadCustomers)

async function loadCustomers() {
  const res = await customerService.getPaged(page.value, perPage.value)
  customers.value = res.data.data || []
  totalCount.value = res.data.totalCount || 0
}

watch([page, perPage], loadCustomers)

const filtered = computed(() => {
  if (!searchTerm.value.trim()) return customers.value
  const t = searchTerm.value.toLowerCase()
  return customers.value.filter(c => {
    const val = normalize(String(c[searchField.value] ?? ''))
    const t2 = normalize(t)
    return searchField.value === 'id' ? val === t2 : val.startsWith(t2)
  })
})

const totalPages = computed(() => Math.ceil(totalCount.value / perPage.value))
const from = computed(() => totalCount.value === 0 ? 0 : (page.value - 1) * perPage.value + 1)
const to = computed(() => Math.min(page.value * perPage.value, totalCount.value))
const paginated = computed(() => filtered.value)
const visiblePages = computed(() => {
  const pages = []
  const start = Math.max(1, page.value - 2)
  const end = Math.min(totalPages.value, page.value + 2)
  for (let i = start; i <= end; i++) pages.push(i)
  return pages
})

function onSearch() { page.value = 1 }

function edit(c) {
  editing.value = true
  editId = c.id
  form.value = { name: c.name, lastName: c.lastName, email: c.email, phone: c.phone, address: c.address, rowVersion: c.rowVersion }
  showModal.value = true
}

async function save() {
  // Nombre
  if (!form.value.name.trim())
    return showAlert('⚠️ El nombre es obligatorio')
  if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]{2,50}$/.test(form.value.name.trim()))
    return showAlert('⚠️ El nombre solo debe contener letras (mín. 2, máx. 50 caracteres)')

  // Apellido
  if (!form.value.lastName.trim())
    return showAlert('⚠️ El apellido es obligatorio')
  if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]{2,50}$/.test(form.value.lastName.trim()))
    return showAlert('⚠️ El apellido solo debe contener letras (mín. 2, máx. 50 caracteres)')

  // Teléfono
  if (!form.value.phone.trim())
    return showAlert('⚠️ El teléfono es obligatorio')
  if (!/^09\d{8}$/.test(form.value.phone.trim()))
    return showAlert('⚠️ El teléfono debe empezar con 09 y tener 10 dígitos')

  // Dirección
  if (!form.value.address.trim())
    return showAlert('⚠️ La dirección es obligatoria')
  if (form.value.address.trim().length < 5)
    return showAlert('⚠️ La dirección debe tener mínimo 5 caracteres')
  if (form.value.address.trim().length > 80)
    return showAlert('⚠️ La dirección no puede tener más de 80 caracteres')
  if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ]/.test(form.value.address.trim()))
    return showAlert('⚠️ La dirección debe empezar con una letra')
  if (/[.,#-]{2,}/.test(form.value.address.trim()))
    return showAlert('⚠️ La dirección no puede tener caracteres especiales consecutivos')
  if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ0-9\s.,#-]+$/.test(form.value.address.trim()))
    return showAlert('⚠️ La dirección contiene caracteres no válidos')

  // Email
  if (!form.value.email.trim())
    return showAlert('⚠️ El email es obligatorio')
  if (!/^[a-zA-Z][a-zA-Z0-9._-]{4,}@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/.test(form.value.email.trim()))
    return showAlert('⚠️ El email no es válido')
  if (form.value.email.trim().length > 50)
    return showAlert('⚠️ El email no puede tener más de 50 caracteres')

  // Email con dominios válidos
  const dominiosValidos = ['gmail.com','hotmail.com','outlook.com','yahoo.com','icloud.com','live.com','mail.com','protonmail.com','edu.ec','gob.ec','email.com']
  const dominio = form.value.email.trim().split('@')[1]?.toLowerCase()
  if (!dominio || !dominiosValidos.includes(dominio))
    return showAlert('⚠️ Dominio no válido. Use gmail, hotmail, outlook, yahoo, etc.')

  // Teléfono duplicado
  const telefonoDuplicado = customers.value.find(c => 
    c.phone === form.value.phone.trim() && c.id !== editId
  )
  if (telefonoDuplicado)
    return showAlert('⚠️ Este teléfono ya está registrado en otro cliente')

  // Email duplicado
  const emailDuplicado = customers.value.find(c => 
    c.email.toLowerCase() === form.value.email.trim().toLowerCase() && c.id !== editId
  )
  if (emailDuplicado)
    return showAlert('⚠️ Este email ya está registrado en otro cliente')

  form.value.name = form.value.name.trim().replace(/\s{2,}/g, ' ').toUpperCase()
form.value.lastName = form.value.lastName.trim().replace(/\s{2,}/g, ' ').toUpperCase()
form.value.address = form.value.address.trim().replace(/\s{2,}/g, ' ').toUpperCase()
form.value.email = form.value.email.trim().toLowerCase()

try {
    if (editing.value) {
      await customerService.update(editId, form.value)
    } else {
      await customerService.create(form.value)
    }
    closeModal()
    loadCustomers()
    showAlert('✅ Cliente guardado correctamente', 'success')
  } catch (e) {
    const msg = e.response?.data?.message || e.message || 'Error al guardar'
    showAlert('❌ ' + msg)
    if (msg.includes('modificado por otro usuario')) {
      closeModal()
      await loadCustomers()
    }
  }
}

async function remove(id) {
  pendingDeleteId = id
  showConfirmDelete.value = true
}

async function confirmDelete() {
  await customerService.delete(pendingDeleteId)
  showConfirmDelete.value = false
  pendingDeleteId = null
  loadCustomers()
}

function closeModal() {
  showModal.value = false
  editing.value = false
  editId = null
  form.value = { name: '', lastName: '', email: '', phone: '', address: '', rowVersion: '' }
}
</script>