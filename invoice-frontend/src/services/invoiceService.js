import api from './api'

export default {
    getAll() {
        return api.get('/invoices/all')
    },
    getPaged(page = 1, pageSize = 10) {
        return api.get(`/invoices?page=${page}&pageSize=${pageSize}`)
    },
    getById(id) {
        return api.get(`/invoices/${id}`)
    },
    create(invoice) {
        return api.post('/invoices', invoice)
    },
    delete(id) {
        return api.delete(`/invoices/${id}`)
    }
}