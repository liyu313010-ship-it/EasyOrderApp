import api from '../utils/api'
import { config } from '../config'

export interface Category {
  id: number
  name: string
  description: string
  icon: string
  sortOrder: number
  isActive: boolean
}

export interface MenuItem {
  id: number
  name: string
  description: string
  imageUrl: string
  price: number
  categoryId: number
  categoryName: string
  isAvailable: boolean
  isRecommended: boolean
  isSpicy: boolean
  spiceOptions: string
  sortOrder: number
}

export interface TableStatus {
  number: number
  isOccupied: boolean
}

export interface OrderItem {
  id: number
  menuItemId: number
  menuItemName: string
  menuItemImage: string
  quantity: number
  unitPrice: number
  subtotal: number
  remark: string
  spiceLevel: string
}

export interface Order {
  id: number
  orderNumber: string
  userId: number
  totalAmount: number
  discountAmount: number
  finalAmount: number
  status: string
  orderType: 'DineIn' | 'Delivery'
  remark: string
  tableNumber: string
  peopleCount: number
  paymentMethod: string
  paidAt: string | null
  createdAt: string
  orderItems: OrderItem[]
  appliedCouponTitle?: string
  invoiceTitle?: string
  invoiceTaxNo?: string
  invoiceEmail?: string
}

export interface CartItem {
  menuItem: MenuItem
  quantity: number
  spiceLevel: string
}

export interface Address {
  id: number
  name: string
  phone: string
  detail: string
  isDefault: boolean
}

export interface InvoiceProfile {
  title: string
  taxNo: string
  email: string
}

export interface MessageItem {
  id: number
  title: string
  body: string
  time: string
  read: boolean
}

export interface ChatMessage {
  id: number
  userId: number
  senderRole: 'User' | 'Admin'
  content: string
  readByUser: boolean
  readByAdmin: boolean
  createdAt: string
}

export interface ChatConversation {
  userId: number
  username: string
  avatarUrl?: string | null
  lastContent: string
  lastAt: string
  unreadForAdmin: number
}

export interface UserCoupon {
  id: number
  title: string
  amount: number
  minSpend: number
  expireAt: string
  used: boolean
}

export interface Coupon {
  id: number
  title: string
  amount: number
  minSpend: number
  expireDays: number
  isActive: boolean
}

export interface User {
  id: number
  username: string
  email: string
  phone: string
  role: string
  isActive: boolean
  createdAt: string
}

export interface SalesStat {
  date: string
  totalAmount: number
  orderCount: number
}

export interface ApiResponse<T> {
  success: boolean
  message: string
  data: T
  errors: string[]
}

export interface AuthResult {
  token: string
  username: string
  userId: number
  role: string
  avatarUrl?: string
}

const resolveAssetUrl = (url: string) => {
  if (!url || /^(https?:|data:|blob:)/i.test(url)) return url
  return `${config.assetBaseUrl}${url.startsWith('/') ? '' : '/'}${url}`
}

const normalizeMenuItem = (item: MenuItem): MenuItem => ({
  ...item,
  imageUrl: resolveAssetUrl(item.imageUrl)
})

const normalizeMenuList = async (request: Promise<ApiResponse<MenuItem[]>>) => {
  const response = await request
  response.data = (response.data || []).map(normalizeMenuItem)
  return response
}

const normalizeMenuDetail = async (request: Promise<ApiResponse<MenuItem>>) => {
  const response = await request
  if (response.data) response.data = normalizeMenuItem(response.data)
  return response
}

export interface PagedResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
  totalPages: number
}

export const menuApi = {
  getCategories: () => api.get<ApiResponse<Category[]>>('/menu/categories'),
  getCategoriesForAdmin: () => api.get<ApiResponse<Category[]>>('/menu/categories/all'),
  
  getCategoryById: (id: number) => api.get<ApiResponse<Category>>(`/menu/categories/${id}`),
  
  getAllMenuItems: () => normalizeMenuList(api.get<ApiResponse<MenuItem[]>>('/menu/items')),
  getAllMenuItemsForAdmin: () => normalizeMenuList(api.get<ApiResponse<MenuItem[]>>('/menu/items/all')),
  
  getMenuItemsByCategory: (categoryId: number) =>
    normalizeMenuList(api.get<ApiResponse<MenuItem[]>>(`/menu/items/category/${categoryId}`)),
  
  getMenuItemById: (id: number) => normalizeMenuDetail(api.get<ApiResponse<MenuItem>>(`/menu/items/${id}`)),

  createCategory: (data: { name: string; description: string; icon: string; sortOrder: number }) =>
    api.post<ApiResponse<Category>>('/menu/categories', data),

  updateCategory: (id: number, data: { name: string; description: string; icon: string; sortOrder: number; isActive: boolean }) =>
    api.put<ApiResponse<Category>>(`/menu/categories/${id}`, data),

  deleteCategory: (id: number) => api.delete<ApiResponse<boolean>>(`/menu/categories/${id}`),

  createMenuItem: (data: {
    name: string
    description: string
    imageUrl: string
    price: number
    categoryId: number
    isAvailable: boolean
    isRecommended: boolean
    isSpicy: boolean
    spiceOptions: string
    sortOrder: number
  }) => api.post<ApiResponse<MenuItem>>('/menu/items', data),

  updateMenuItem: (id: number, data: {
    name: string
    description: string
    imageUrl: string
    price: number
    categoryId: number
    isAvailable: boolean
    isRecommended: boolean
    isSpicy: boolean
    spiceOptions: string
    sortOrder: number
  }) => api.put<ApiResponse<MenuItem>>(`/menu/items/${id}`, data),

  deleteMenuItem: (id: number) => api.delete<ApiResponse<boolean>>(`/menu/items/${id}`)
}

export const tableApi = {
  getStatus: (count: number = 30) => api.get<ApiResponse<TableStatus[]>>(`/tables/status?count=${count}`),
  adminGetQrCodes: () => api.get<ApiResponse<{ id: number; tableNumber: string; qrContent: string; updatedAt: string }[]>>('/tables/qrcodes'),
  adminUpsertQrCode: (data: { tableNumber: string; qrContent?: string }) =>
    api.post<ApiResponse<{ id: number; tableNumber: string; qrContent: string; updatedAt: string }>>('/tables/qrcodes', data)
}

export const orderApi = {
  getOrdersByUserId: (userId: number) => 
    api.get<ApiResponse<Order[]>>(`/orders/user/${userId}`),
  
  getAllOrders: (page = 1, pageSize = 50) =>
    api.get<ApiResponse<PagedResult<Order>>>(`/orders?page=${page}&pageSize=${pageSize}`),

  getOrderById: (id: number) => api.get<ApiResponse<Order>>(`/orders/${id}`),
  
  createOrder: (data: {
    clientRequestId: string
    orderItems: { menuItemId: number; quantity: number; remark: string }[]
    remark: string
    tableNumber: string
    peopleCount: number
    orderType: string
    addressId?: number
  }) => api.post<ApiResponse<Order>>('/orders', data),
  
  updateOrderStatus: (id: number, status: string) => 
    api.put<ApiResponse<Order>>(`/orders/${id}/status`, { status }),
  
  processPayment: (data: { orderId: number; paymentMethod: string; idempotencyKey: string }) => 
    api.post<ApiResponse<Order>>('/orders/payment', data),

  settleOrder: (orderId: number, data: { idempotencyKey: string; paymentMethod: string; userCouponId?: number; addressId?: number; needInvoice: boolean }) =>
    api.post<ApiResponse<Order>>(`/orders/${orderId}/settle`, data),

  issueInvoice: (id: number, data: { title: string; taxNo: string; email: string; saveToProfile: boolean }) =>
    api.post<ApiResponse<Order>>(`/orders/${id}/invoice`, data)
}

export const authApi = {
  login: (username: string, password: string) => 
    api.post<ApiResponse<AuthResult>>('/auth/login', {
      username,
      password
    }),
  
  register: (username: string, password: string, email: string, phone: string) => 
    api.post<ApiResponse<AuthResult>>('/auth/register', {
      username,
      password,
      email,
      phone
    }),
  
  wechatLogin: (code: string) => 
    api.post<ApiResponse<AuthResult>>('/auth/wechat-login', {
      code
    })
}

export const addressApi = {
  getMine: () => api.get<ApiResponse<Address[]>>('/addresses'),
  create: (data: { name: string; phone: string; detail: string; isDefault: boolean }) =>
    api.post<ApiResponse<Address>>('/addresses', data),
  update: (id: number, data: { name: string; phone: string; detail: string; isDefault: boolean }) =>
    api.put<ApiResponse<Address>>(`/addresses/${id}`, data),
  remove: (id: number) => api.delete<ApiResponse<boolean>>(`/addresses/${id}`),
  setDefault: (id: number) => api.post<ApiResponse<boolean>>(`/addresses/${id}/default`, {})
}

export const invoiceApi = {
  getMine: () => api.get<ApiResponse<InvoiceProfile>>('/invoice'),
  save: (data: { title: string; taxNo: string; email: string }) => api.put<ApiResponse<InvoiceProfile>>('/invoice', data)
}

export const messageApi = {
  getMine: () => api.get<ApiResponse<MessageItem[]>>('/messages'),
  markRead: (id: number) => api.post<ApiResponse<boolean>>(`/messages/${id}/read`, {}),
  getUnreadCount: () => api.get<ApiResponse<number>>('/messages/unread-count'),
  adminSend: (data: { userId: number; title: string; body: string }) =>
    api.post<ApiResponse<boolean>>('/messages/admin/send', data)
}

export const chatApi = {
  getMine: () => api.get<ApiResponse<ChatMessage[]>>('/chat/me'),
  sendMine: (data: { content: string }) => api.post<ApiResponse<ChatMessage>>('/chat/me', data),
  getMyUnreadCount: () => api.get<ApiResponse<number>>('/chat/me/unread-count'),

  adminGetConversations: () => api.get<ApiResponse<ChatConversation[]>>('/chat/admin/conversations'),
  adminGetChat: (userId: number) => api.get<ApiResponse<ChatMessage[]>>(`/chat/admin/users/${userId}`),
  adminSend: (userId: number, data: { content: string }) => api.post<ApiResponse<ChatMessage>>(`/chat/admin/users/${userId}`, data)
}

export const couponApi = {
  getMine: () => api.get<ApiResponse<UserCoupon[]>>('/coupons'),
  use: (id: number) => api.post<ApiResponse<boolean>>(`/coupons/${id}/use`, {}),
  
  // Admin
  getAllForAdmin: () => api.get<ApiResponse<Coupon[]>>('/coupons/admin'),
  create: (data: { title: string; amount: number; minSpend: number; expireDays: number }) =>
    api.post<ApiResponse<Coupon>>('/coupons', data),
  delete: (id: number) => api.delete<ApiResponse<boolean>>(`/coupons/${id}`),
  distribute: (couponId: number) => api.post<ApiResponse<boolean>>(`/coupons/${couponId}/distribute`, {}),
  grantToUser: (couponId: number, userId: number) => api.post<ApiResponse<boolean>>(`/coupons/${couponId}/grant`, { userId })
}

export const userApi = {
  getAll: (page = 1, pageSize = 50) =>
    api.get<ApiResponse<PagedResult<User>>>(`/users?page=${page}&pageSize=${pageSize}`),
  getProfile: () => api.get<ApiResponse<User>>('/users/profile'),
  updateStatus: (id: number, isActive: boolean) => api.put<ApiResponse<boolean>>(`/users/${id}/status`, { isActive }),
  resetPassword: (id: number) =>
    api.post<ApiResponse<{ temporaryPassword: string }>>(`/users/${id}/reset-password`, {}),
  updateProfile: (data: { phone?: string; email?: string; avatarUrl?: string }) =>  
    api.put<ApiResponse<{ id: number; username: string; email: string; phone: string; avatarUrl: string }>>('/users/profile', data)
}

export const salesApi = {
  getStats: (period: string) => api.get<ApiResponse<SalesStat[]>>(`/orders/stats?period=${period}`)
}

export interface Review {
  id: number
  userId: number
  username: string
  menuItemId: number
  menuItemName: string
  rating: number
  comment: string
  createdAt: string
}

export const reviewApi = {
  create: (data: { orderId: number; menuItemId: number; rating: number; comment: string }) =>
    api.post<ApiResponse<Review>>('/review', data),
  
  getByMenuItem: (menuItemId: number) =>
    api.get<ApiResponse<Review[]>>(`/review/menu/${menuItemId}`),
  
  getAllForAdmin: () => api.get<ApiResponse<Review[]>>('/review/admin'),
  
  delete: (id: number) => api.delete<ApiResponse<boolean>>(`/review/${id}`)
}
