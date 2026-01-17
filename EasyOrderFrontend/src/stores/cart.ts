import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { MenuItem, CartItem } from '../api'

export const useCartStore = defineStore('cart', () => {
  const cartItems = ref<CartItem[]>([])
  const tableNumber = ref('')
  const peopleCount = ref<number>(1)

  const totalCount = computed(() => {
    return cartItems.value.reduce((total, item) => total + item.quantity, 0)
  })

  const totalPrice = computed(() => {
    return cartItems.value.reduce((total, item) => total + item.menuItem.price * item.quantity, 0)
  })

  const addToCart = (menuItem: MenuItem, quantity: number = 1, spiceLevel: string = '') => {
    // 查找同一菜品且同一辣度的现有项
    const existingItem = cartItems.value.find(item => 
      item.menuItem.id === menuItem.id && 
      (item.spiceLevel || '') === (spiceLevel || '')
    )
    
    if (existingItem) {
      existingItem.quantity += quantity
    } else {
      cartItems.value.push({
        menuItem,
        quantity,
        spiceLevel
      })
    }
    
    uni.showToast({
      title: '已加入购物车',
      icon: 'success',
      duration: 1500
    })
  }

  const removeFromCart = (menuItemId: number, spiceLevel: string = '') => {
    const index = cartItems.value.findIndex(item => 
      item.menuItem.id === menuItemId && 
      (item.spiceLevel || '') === (spiceLevel || '')
    )
    if (index > -1) {
      cartItems.value.splice(index, 1)
    }
  }

  const updateQuantity = (menuItemId: number, quantity: number, spiceLevel: string = '') => {
    const item = cartItems.value.find(item => 
      item.menuItem.id === menuItemId && 
      (item.spiceLevel || '') === (spiceLevel || '')
    )
    if (item) {
      if (quantity <= 0) {
        removeFromCart(menuItemId, spiceLevel)
      } else {
        item.quantity = quantity
      }
    }
  }

  const clearCart = () => {
    cartItems.value = []
  }

  const setTableNumber = (number: string) => {
    tableNumber.value = number
  }

  const setPeopleCount = (count: number) => {
    peopleCount.value = Math.max(1, Math.min(20, count))
  }

  return {
    cartItems,
    tableNumber,
    peopleCount,
    totalCount,
    totalPrice,
    addToCart,
    removeFromCart,
    updateQuantity,
    clearCart,
    setTableNumber,
    setPeopleCount
  }
}, {
  persist: true
})
