import api from './api'

export default {
    getAll() {
        return api.get('/products/all')
    },
    getPaged(page = 1, pageSize = 10) {
        return api.get(`/products?page=${page}&pageSize=${pageSize}`)
    },
    getById(id) {
        return api.get(`/products/${id}`)
    },
    search(term) {
        return api.get(`/products/search?term=${term}`)
    },
    create(product) {
        return api.post('/products', product)
    },
    update(id, product) {
        return api.put(`/products/${id}`, product)
    },
    delete(id) {
        return api.delete(`/products/${id}`)
    }
}