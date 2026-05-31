import api from './api'

export default {
    getAll() {
        return api.get('/customers/all')
    },
    getPaged(page = 1, pageSize = 10) {
        return api.get(`/customers?page=${page}&pageSize=${pageSize}`)
    },
    getById(id) {
        return api.get(`/customers/${id}`)
    },
    search(term) {
        return api.get(`/customers/search?term=${term}`)
    },
    create(customer) {
        return api.post('/customers', customer)
    },
    update(id, customer) {
        return api.put(`/customers/${id}`, customer)
    },
    delete(id) {
        return api.delete(`/customers/${id}`)
    }
}