<template>
  <view class="page">
    <view class="tabs"><text :class="{ active: tab === 'items' }" @tap="tab = 'items'">菜品</text><text :class="{ active: tab === 'categories' }" @tap="tab = 'categories'">分类</text></view>

    <template v-if="tab === 'categories'">
      <view class="card form">
        <text class="title">{{ categoryForm.id ? '编辑分类' : '新增分类' }}</text>
        <input v-model="categoryForm.name" class="input" placeholder="分类名称" />
        <input v-model="categoryForm.description" class="input" placeholder="分类描述" />
        <input v-model="categoryForm.icon" class="input" placeholder="图标，例如 🍜" />
        <input v-model="categoryForm.sortOrder" class="input" type="number" placeholder="排序" />
        <view class="actions"><button class="primary" @tap="saveCategory">保存</button><button v-if="categoryForm.id" @tap="resetCategory">取消</button></view>
      </view>
      <view v-for="category in categories" :key="category.id" class="card row">
        <text class="emoji">{{ category.icon || '🍽️' }}</text>
        <view class="grow"><text class="name">{{ category.name }}</text><text class="muted">{{ category.description }}</text></view>
        <text class="link" @tap="editCategory(category)">编辑</text><text class="danger" @tap="removeCategory(category)">删除</text>
      </view>
    </template>

    <template v-else>
      <view class="card form">
        <text class="title">{{ itemForm.id ? '编辑菜品' : '新增菜品' }}</text>
        <input v-model="itemForm.name" class="input" placeholder="菜品名称" />
        <input v-model="itemForm.description" class="input" placeholder="菜品描述" />
        <input v-model="itemForm.price" class="input" type="digit" placeholder="价格" />
        <picker :range="categories" range-key="name" :value="categoryIndex" @change="pickCategory">
          <view class="input picker">{{ categories[categoryIndex]?.name || '选择分类' }}</view>
        </picker>
        <view class="image-row"><input v-model="itemForm.imageUrl" class="input grow" placeholder="图片地址" /><button class="upload" @tap="chooseImage">上传</button></view>
        <image v-if="itemForm.imageUrl" :src="itemForm.imageUrl" class="preview" mode="aspectFill" />
        <input v-model="itemForm.spiceOptions" class="input" placeholder="辣度选项，逗号分隔" />
        <view class="switches"><label><switch :checked="itemForm.isAvailable" @change="setAvailable" />上架</label><label><switch :checked="itemForm.isRecommended" @change="setRecommended" />推荐</label></view>
        <view class="actions"><button class="primary" @tap="saveItem">保存</button><button v-if="itemForm.id" @tap="resetItem">取消</button></view>
      </view>
      <view v-for="item in items" :key="item.id" class="card row">
        <image v-if="item.imageUrl" :src="item.imageUrl" class="thumb" mode="aspectFill" /><text v-else class="emoji">🍽️</text>
        <view class="grow"><text class="name">{{ item.name }} · ¥{{ item.price }}</text><text class="muted">{{ item.categoryName }} · {{ item.isAvailable ? '已上架' : '已下架' }}</text></view>
        <text class="link" @tap="editItem(item)">编辑</text><text class="danger" @tap="removeItem(item)">删除</text>
      </view>
    </template>
  </view>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { menuApi, type Category, type MenuItem } from '../../api'
import { config } from '../../config'
import { useUserStore } from '../../stores/user'

const userStore = useUserStore()
const tab = ref<'items' | 'categories'>('items')
const categories = ref<Category[]>([])
const items = ref<MenuItem[]>([])
const categoryForm = ref({ id: 0, name: '', description: '', icon: '', sortOrder: '10', isActive: true })
const itemForm = ref({ id: 0, name: '', description: '', imageUrl: '', price: '', categoryId: 0, isAvailable: true, isRecommended: false, isSpicy: false, spiceOptions: '', sortOrder: '10' })
const categoryIndex = computed(() => Math.max(0, categories.value.findIndex(x => x.id === itemForm.value.categoryId)))

const guardAdmin = () => {
  userStore.initFromStorage()
  if (userStore.isLoggedIn && userStore.role === 'Admin') return true
  uni.showToast({ title: '无管理员权限', icon: 'none' }); setTimeout(() => uni.navigateBack(), 800); return false
}

const load = async () => {
  if (!guardAdmin()) return
  const [categoryResponse, itemResponse] = await Promise.all([menuApi.getCategoriesForAdmin(), menuApi.getAllMenuItemsForAdmin()])
  if (categoryResponse.success && categoryResponse.data) categories.value = categoryResponse.data
  if (itemResponse.success && itemResponse.data) items.value = itemResponse.data
  if (!itemForm.value.categoryId && categories.value[0]) itemForm.value.categoryId = categories.value[0].id
}

const resetCategory = () => { categoryForm.value = { id: 0, name: '', description: '', icon: '', sortOrder: '10', isActive: true } }
const editCategory = (x: Category) => { categoryForm.value = { ...x, sortOrder: String(x.sortOrder) }; tab.value = 'categories' }
const saveCategory = async () => {
  const f = categoryForm.value
  if (!f.name.trim()) return uni.showToast({ title: '请输入分类名称', icon: 'none' })
  const payload = { name: f.name.trim(), description: f.description, icon: f.icon, sortOrder: Number(f.sortOrder) || 0 }
  const response = f.id ? await menuApi.updateCategory(f.id, { ...payload, isActive: f.isActive }) : await menuApi.createCategory(payload)
  if (response.success) { resetCategory(); await load() } else uni.showToast({ title: response.message, icon: 'none' })
}
const removeCategory = (x: Category) => uni.showModal({ title: '删除分类', content: `确认删除「${x.name}」？`, success: async r => { if (r.confirm) { const result = await menuApi.deleteCategory(x.id); if (result.success) await load(); else uni.showToast({ title: result.message, icon: 'none' }) } } })

const resetItem = () => { itemForm.value = { id: 0, name: '', description: '', imageUrl: '', price: '', categoryId: categories.value[0]?.id || 0, isAvailable: true, isRecommended: false, isSpicy: false, spiceOptions: '', sortOrder: '10' } }
const editItem = (x: MenuItem) => { itemForm.value = { ...x, price: String(x.price), sortOrder: String(x.sortOrder), spiceOptions: x.spiceOptions || '' }; tab.value = 'items' }
const pickCategory = (event: any) => { itemForm.value.categoryId = categories.value[Number(event.detail.value)]?.id || 0 }
const setAvailable = (event: any) => { itemForm.value.isAvailable = Boolean(event.detail.value) }
const setRecommended = (event: any) => { itemForm.value.isRecommended = Boolean(event.detail.value) }
const saveItem = async () => {
  const f = itemForm.value
  if (!f.name.trim() || !f.categoryId) return uni.showToast({ title: '请填写名称和分类', icon: 'none' })
  const payload = { name: f.name.trim(), description: f.description, imageUrl: f.imageUrl, price: Number(f.price) || 0, categoryId: f.categoryId, isAvailable: f.isAvailable, isRecommended: f.isRecommended, isSpicy: Boolean(f.spiceOptions), spiceOptions: f.spiceOptions, sortOrder: Number(f.sortOrder) || 0 }
  const response = f.id ? await menuApi.updateMenuItem(f.id, payload) : await menuApi.createMenuItem(payload)
  if (response.success) { resetItem(); await load() } else uni.showToast({ title: response.message, icon: 'none' })
}
const removeItem = (x: MenuItem) => uni.showModal({ title: '删除菜品', content: `确认删除「${x.name}」？`, success: async r => { if (r.confirm) { const result = await menuApi.deleteMenuItem(x.id); if (result.success) await load(); else uni.showToast({ title: result.message, icon: 'none' }) } } })

const chooseImage = () => uni.chooseImage({ count: 1, sizeType: ['compressed'], success: result => {
  uni.uploadFile({ url: `${config.baseUrl}/files/upload`, filePath: result.tempFilePaths[0], name: 'file', header: { Authorization: `Bearer ${uni.getStorageSync('token')}` }, success: upload => {
    try { const body = JSON.parse(upload.data); if (body.success) itemForm.value.imageUrl = body.data.url; else throw new Error() } catch { uni.showToast({ title: '图片上传失败', icon: 'none' }) }
  } })
} })

onMounted(load)
</script>

<style scoped>
.page { min-height: 100vh; padding: 24rpx; background: #f5f5f5; }
.tabs { display: flex; margin-bottom: 20rpx; padding: 8rpx; border-radius: 18rpx; background: #fff; }
.tabs text { flex: 1; padding: 18rpx; text-align: center; color: #777; border-radius: 14rpx; }
.tabs .active { color: #ff6b35; font-weight: 700; background: #fff5f0; }
.card { padding: 26rpx; margin-bottom: 18rpx; border-radius: 20rpx; background: #fff; }
.title, .name, .muted { display: block; }.title { margin-bottom: 18rpx; font-size: 32rpx; font-weight: 700; }
.input { box-sizing: border-box; width: 100%; height: 76rpx; padding: 0 18rpx; margin-bottom: 14rpx; border: 1rpx solid #ddd; border-radius: 12rpx; }
.picker { line-height: 76rpx; color: #555; }.row, .image-row, .switches, .actions { display: flex; align-items: center; gap: 14rpx; }
.grow { flex: 1; }.emoji { width: 72rpx; font-size: 40rpx; }.thumb { width: 78rpx; height: 78rpx; border-radius: 12rpx; }
.name { font-size: 28rpx; font-weight: 700; }.muted { margin-top: 6rpx; color: #999; font-size: 23rpx; }
.link, .danger { color: #ff6b35; font-size: 25rpx; }.danger { color: #f44336; }
button { margin: 0; font-size: 25rpx; }.primary { color: #fff; background: #ff6b35; }.upload { flex-shrink: 0; }
.preview { width: 180rpx; height: 140rpx; margin-bottom: 14rpx; border-radius: 12rpx; }.switches { margin: 16rpx 0; }.switches label { font-size: 25rpx; }
</style>
