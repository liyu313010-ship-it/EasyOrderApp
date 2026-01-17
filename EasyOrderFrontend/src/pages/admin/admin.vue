<template>
  <view class="admin-page">
    <view class="card header">
      <text class="title">后台管理</text>
      <text class="subtitle">仅管理员可操作</text>
    </view>

    <view class="card" v-if="activeTab === 'home'">
      <view class="admin-menu">
        <view class="menu-item" @tap="openTab('category')">
          <text>分类管理</text>
        </view>
        <view class="menu-item" @tap="openTab('menu')">
          <text>菜品管理</text>
        </view>
        <view class="menu-item" @tap="openTab('order')">
          <text>订单管理</text>
        </view>
        <view class="menu-item" @tap="openTab('qrcode')">
          <text>桌码管理</text>
        </view>
      </view>
    </view>

    <view class="card" v-else>
      <view class="list-header">
        <text class="link" @tap="goHome">返回</text>
        <text class="section-title">{{ moduleTitle }}</text>
        <text class="link" @tap="openTab(activeTab)">刷新</text>
      </view>
    </view>

    <view v-if="activeTab === 'sales'" class="card">
      <view class="list-header">
        <text class="section-title">销售统计</text>
        <view class="period-selector">
          <text class="period-opt" :class="{active: salesPeriod==='week'}" @click="loadSales('week')">周</text>
          <text class="period-opt" :class="{active: salesPeriod==='month'}" @click="loadSales('month')">月</text>
          <text class="period-opt" :class="{active: salesPeriod==='year'}" @click="loadSales('year')">年</text>
        </view>
      </view>
      <view v-if="loadingSales" class="loading"><text>加载中...</text></view>
      <view v-else class="sales-list">
        <view class="sales-summary">
          <view class="summary-item">
            <text class="summary-val">¥{{ salesStats.reduce((acc, s) => acc + s.totalAmount, 0).toFixed(2) }}</text>
            <text class="summary-label">总销售额</text>
          </view>
          <view class="summary-item">
            <text class="summary-val">{{ salesStats.reduce((acc, s) => acc + s.orderCount, 0) }}</text>
            <text class="summary-label">总订单数</text>
          </view>
        </view>
        <view class="chart-list">
          <view v-for="stat in salesStats" :key="stat.date" class="stat-row">
             <text class="stat-date">{{ stat.date }}</text>
             <view class="stat-bar-container">
               <view class="stat-bar" :style="{ width: (stat.totalAmount / (Math.max(...salesStats.map(s=>s.totalAmount)) || 1) * 100) + '%' }"></view>
             </view>
             <text class="stat-amount">¥{{ stat.totalAmount }}</text>
          </view>
        </view>
      </view>
    </view>

    <view v-if="activeTab === 'chat'" class="card">
      <view class="list-header">
        <text class="section-title">用户消息</text>
        <text class="link" @tap="loadChatConversations">刷新</text>
      </view>
      <view class="chat-admin">
        <view class="conv-list">
          <view v-if="loadingChatConversations" class="loading"><text>加载中...</text></view>
          <view v-else-if="chatConversations.length === 0" class="empty"><text class="empty-text">暂无会话</text></view>
          <view v-else class="user-list">
            <view
              v-for="c in chatConversations"
              :key="c.userId"
              class="admin-row"
              :class="{ active: selectedChatUserId === c.userId }"
              @tap="selectConversation(c)"
            >
              <view v-if="!c.avatarUrl" class="thumb placeholder">
                <text class="thumb-emoji">👤</text>
              </view>
              <image v-else class="thumb" :src="c.avatarUrl" mode="aspectFill"></image>
              <view class="row-meta grow">
                <text class="row-title">{{ c.username || ('用户#' + c.userId) }}</text>
                <text class="row-sub">{{ c.lastContent }}</text>
              </view>
              <view class="row-actions">
                <view v-if="c.unreadForAdmin > 0" class="badge">{{ c.unreadForAdmin }}</view>
                <text class="row-sub">{{ formatTime(c.lastAt) }}</text>
              </view>
            </view>
          </view>
        </view>

        <view class="conv-detail">
          <view v-if="!selectedChatUserId" class="empty"><text class="empty-text">请选择一个用户会话</text></view>
          <view v-else>
            <view class="chat-head">
              <text class="chat-title">与 {{ selectedChatUsername || ('用户#' + selectedChatUserId) }} 沟通</text>
              <text class="link" @tap="loadAdminChat">刷新</text>
            </view>
            <scroll-view class="chat-scroll" scroll-y :scroll-into-view="adminChatScrollIntoView">
              <view v-if="loadingAdminChat" class="loading"><text>加载中...</text></view>
              <view v-else-if="adminChatList.length === 0" class="empty"><text class="empty-text">暂无聊天记录</text></view>
              <view v-else class="chat-list">
                <view
                  v-for="m in adminChatList"
                  :key="m.id"
                  class="chat-row"
                  :class="{ me: m.senderRole === 'Admin' }"
                  :id="`admin-msg-${m.id}`"
                >
                  <view v-if="m.senderRole === 'User'" class="avatar-wrap">
                    <image v-if="selectedChatAvatarUrl" :src="selectedChatAvatarUrl" class="avatar-img" mode="aspectFill"></image>
                    <text v-else class="avatar-emoji">👤</text>
                  </view>
                  <view class="bubble">
                    <text class="bubble-text">{{ m.content }}</text>
                    <text class="bubble-time">{{ formatTime(m.createdAt) }}</text>
                  </view>
                  <view v-if="m.senderRole === 'Admin'" class="avatar-wrap">
                    <text class="avatar-emoji">🛎️</text>
                  </view>
                </view>
              </view>
            </scroll-view>
            <view class="chat-input">
              <input class="input" v-model="adminChatText" placeholder="回复消息..." :disabled="adminSending" />
              <button class="btn btn-primary" :class="{ disabled: adminSending || !adminChatText.trim() }" :disabled="adminSending || !adminChatText.trim()" @tap="adminSendChat">
                {{ adminSending ? '发送中' : '发送' }}
              </button>
            </view>
          </view>
        </view>
      </view>
    </view>

    <view v-if="activeTab === 'user'" class="card">
      <view class="list-header">
        <text class="section-title">用户管理</text>
        <text class="link" @click="loadUsers">刷新</text>
      </view>
      <view v-if="loadingUsers" class="loading"><text>加载中...</text></view>
      <view v-else class="user-list">
        <view v-for="u in users" :key="u.id" class="admin-row">
          <view class="row-meta grow">
            <text class="row-title">{{ u.username }} <text class="role-tag" v-if="u.role==='Admin'">管理员</text></text>
            <text class="row-sub">{{ u.phone || '无电话' }} · {{ formatTime(u.createdAt) }}注册</text>
          </view>
          <view class="row-actions">
            <button class="btn btn-sm" :class="u.isActive ? 'btn-outline' : 'btn-success'" @click="toggleUserStatus(u)">
              {{ u.isActive ? '禁用' : '启用' }}
            </button>
          </view>
        </view>
      </view>
    </view>

    <view v-if="activeTab === 'coupon'" class="card">
      <text class="section-title">发放优惠券</text>
      <view class="form-item">
        <text class="label">标题</text>
        <input class="input" v-model="couponForm.title" placeholder="例如：新春红包" />
      </view>
      <view class="form-item">
        <text class="label">金额</text>
        <input class="input" v-model="couponForm.amount" type="number" placeholder="50" />
      </view>
      <view class="form-item">
        <text class="label">最低消费</text>
        <input class="input" v-model="couponForm.minSpend" type="number" placeholder="100" />
      </view>
      <view class="form-item">
        <text class="label">有效期(天)</text>
        <input class="input" v-model="couponForm.expireDays" type="number" placeholder="30" />
      </view>
      <button class="btn btn-primary btn-block" :disabled="saving" @click="createCoupon">创建并保存</button>
      
      <view class="divider"></view>
      
      <view class="list-header">
        <text class="section-title">优惠券列表</text>
        <text class="link" @click="loadCoupons">刷新</text>
      </view>
      <view v-if="loadingCoupons" class="loading"><text>加载中...</text></view>
      <view v-else class="coupon-list">
        <view v-for="c in coupons" :key="c.id" class="admin-row">
          <view class="row-meta grow">
            <text class="row-title">{{ c.title }}</text>
            <text class="row-sub">¥{{ c.amount }} (满{{ c.minSpend }}可用) · {{ c.expireDays }}天有效</text>
          </view>
          <view class="row-actions">
            <text class="row-action" @click="distributeCoupon(c)">全员发放</text>
            <text class="row-action danger" @click="deleteCoupon(c)">删除</text>
          </view>
        </view>
      </view>
    </view>

    <view v-if="activeTab === 'review'" class="card">
      <view class="list-header">
        <text class="section-title">评价管理</text>
        <text class="link" @click="loadReviews">刷新</text>
      </view>
      <view v-if="loadingReviews" class="loading">
        <text>加载中...</text>
      </view>
      <view v-else-if="allReviews.length === 0" class="empty">
        <text>暂无评价</text>
      </view>
      <view v-else class="review-list">
        <view v-for="review in allReviews" :key="review.id" class="review-row admin-row">
          <view class="row-meta grow">
            <text class="row-title">{{ review.menuItemName }} - {{ review.username }}</text>
            <view class="review-stars">
              <text v-for="s in review.rating" :key="s" class="star-icon">★</text>
            </view>
            <text class="row-sub">{{ review.comment || '无内容' }}</text>
            <text class="row-sub time">{{ formatTime(review.createdAt) }}</text>
          </view>
          <view class="row-actions">
            <text class="row-action danger" @click="deleteReview(review.id)">删除</text>
          </view>
        </view>
      </view>
    </view>

    <view v-if="activeTab === 'order'" class="order-list-section">
      <view class="card">
        <view class="list-header">
          <text class="section-title">餐厅订单</text>
          <text class="link" @click="loadOrders">刷新</text>
        </view>
        
        <view v-if="loadingOrders" class="loading">
          <text>加载中...</text>
        </view>
        
        <view v-else-if="activeOrders.length === 0" class="empty">
          <text>暂无进行中订单</text>
        </view>
        
        <view v-else class="orders">
          <view v-for="order in activeOrders" :key="order.id" class="order-card card">
            <view class="order-header">
              <view class="table-tag">
                <text class="table-num">桌号 {{ order.tableNumber }}</text>
                <text class="people-count">{{ order.peopleCount }}人</text>
              </view>
              <text class="order-status" :class="order.status">{{ statusText(order.status) }}</text>
            </view>
            
            <view class="order-items">
              <view v-for="item in order.orderItems" :key="item.id" class="order-item">
                <text class="item-name">{{ item.menuItemName }}</text>
                <text class="item-qty">x{{ item.quantity }}</text>
                <text class="item-remark" v-if="item.remark">({{ item.remark }})</text>
                <text class="item-spice" v-if="item.spiceLevel">({{ item.spiceLevel }})</text>
              </view>
            </view>
            
            <view class="order-remark" v-if="order.remark">
              <text class="remark-label">整单备注：</text>
              <text class="remark-content">{{ order.remark }}</text>
            </view>
            
            <view class="order-footer">
              <text class="order-time">{{ formatTime(order.createdAt) }}</text>
              <view class="actions">
                <button 
                  v-if="order.status === 'Submitted'" 
                  class="btn btn-sm btn-primary" 
                  @click="updateOrderStatus(order.id, 'Preparing')"
                >接单</button>
                <button 
                  v-if="order.status === 'Preparing'" 
                  class="btn btn-sm btn-success" 
                  @click="updateOrderStatus(order.id, 'Served')"
                >上菜</button>
                <button 
                  v-if="order.status === 'Served'" 
                  class="btn btn-sm btn-outline" 
                  @click="updateOrderStatus(order.id, 'Paid')"
                >完成/结算</button>
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>

    <view v-if="activeTab === 'qrcode'" class="card">
      <view class="list-header">
        <text class="section-title">桌码管理</text>
        <text class="link" @tap="loadQrCodes">刷新</text>
      </view>
      <view class="form-item">
        <text class="label">桌号</text>
        <input class="input" v-model="qrcodeTableNumber" placeholder="例如：A01" />
      </view>
      <button class="btn btn-primary btn-block" :disabled="saving" @click="generateQrcode">生成并保存</button>
      
      <view class="qrcode-result">
        <canvas canvas-id="qrcode" id="qrcode" class="qrcode-canvas" :style="{ width: '200px', height: '200px', display: qrcodeSrc ? 'none' : 'block' }"></canvas>
        <image v-if="qrcodeSrc" class="qrcode-image" :src="qrcodeSrc" mode="widthFix" @longpress="saveQrcode"></image>
        <text v-if="qrcodeSrc" class="hint">长按保存图片或直接打印</text>
      </view>

      <canvas canvas-id="qrcode_list" id="qrcode_list" class="qrcode-canvas qrcode-hidden"></canvas>

      <view class="qrcode-list">
        <view v-if="loadingQrCodes" class="loading"><text>加载中...</text></view>
        <view v-else-if="qrCodes.length === 0" class="empty"><text class="empty-text">暂无桌码</text></view>
        <view v-else class="codes">
          <view v-for="c in qrCodes" :key="c.id" class="code-row">
            <view class="row-meta grow">
              <text class="row-title">桌号：{{ c.tableNumber }}</text>
              <text class="row-sub">{{ c.updatedAt }}</text>
            </view>
            <view class="row-actions">
              <image v-if="c.imageSrc" class="code-img" :src="c.imageSrc" mode="aspectFill" @longpress="saveQrImage(c.imageSrc)"></image>
              <text v-else class="row-sub">生成中...</text>
            </view>
          </view>
        </view>
      </view>
    </view>

    <view v-if="activeTab === 'category'" class="card">
      <text class="section-title">新增分类</text>
      <view class="form-item">
        <text class="label">名称</text>
        <input class="input" v-model="categoryForm.name" placeholder="例如：新品" />
      </view>
      <view class="form-item">
        <text class="label">描述</text>
        <input class="input" v-model="categoryForm.description" placeholder="例如：本季新品" />
      </view>
      <view class="form-item">
        <text class="label">图标</text>
        <input class="input" v-model="categoryForm.icon" placeholder="例如：🆕" />
        <view class="icon-grid">
          <view v-for="ic in emojiBank" :key="ic" class="icon-cell" :class="{ active: categoryForm.icon === ic }" @click="pickIcon(ic)">
            <text class="icon-text">{{ ic }}</text>
          </view>
        </view>
      </view>
      <view class="form-item">
        <text class="label">排序</text>
        <input class="input" v-model="categoryForm.sortOrder" type="number" placeholder="例如：10" />
      </view>
      <button class="btn btn-primary btn-block" :disabled="saving" @click="createCategory">
        {{ saving ? '提交中...' : '提交分类' }}
      </button>
    </view>

    <view v-if="activeTab === 'menu'" class="card">
      <text class="section-title">新增菜品</text>

      <view class="form-item">
        <text class="label">所属分类</text>
        <picker :range="categoryNames" :value="categoryIndex" @change="onCategoryChange">
          <view class="picker">
            <text>{{ categoryNames[categoryIndex] || '请选择分类' }}</text>
          </view>
        </picker>
      </view>

      <view class="form-item">
        <text class="label">菜品图片</text>
        <view class="upload-row">
          <button class="btn btn-secondary" @click="chooseImage">选择图片</button>
          <text class="hint">{{ menuForm.imageUrl ? '已选择' : '未选择' }}</text>
        </view>
        <image v-if="menuForm.imageUrl" class="preview" :src="menuForm.imageUrl" mode="aspectFill"></image>
      </view>

      <view class="form-item">
        <text class="label">名称</text>
        <input class="input" v-model="menuForm.name" placeholder="例如：黑椒牛排" />
      </view>
      <view class="form-item">
        <text class="label">描述</text>
        <input class="input" v-model="menuForm.description" placeholder="例如：鲜嫩多汁" />
      </view>
      <view class="form-item">
        <text class="label">图片URL</text>
        <input class="input" v-model="menuForm.imageUrl" placeholder="https://..." />
      </view>
      <view class="form-item">
        <text class="label">价格</text>
        <input class="input" v-model="menuForm.price" type="number" placeholder="例如：88" />
      </view>
      <view class="form-item">
        <text class="label">排序</text>
        <input class="input" v-model="menuForm.sortOrder" type="number" placeholder="例如：10" />
      </view>

      <view class="switches">
        <label class="switch-item">
          <switch :checked="menuForm.isAvailable" @change="(e: any) => (menuForm.isAvailable = e.detail.value)" color="#FF6B35" />
          <text class="switch-text">可售</text>
        </label>
        <label class="switch-item">
          <switch :checked="menuForm.isRecommended" @change="(e: any) => (menuForm.isRecommended = e.detail.value)" color="#FF6B35" />
          <text class="switch-text">推荐</text>
        </label>
        <label class="switch-item">
          <switch :checked="menuForm.isSpicy" @change="(e: any) => (menuForm.isSpicy = e.detail.value)" color="#FF6B35" />
          <text class="switch-text">辣标签</text>
        </label>
      </view>

      <view class="form-item">
        <text class="label">辣度选项（可选）</text>
        <input class="input" v-model="menuForm.spiceOptions" placeholder="例如：不辣,微辣,中辣,特辣（留空=不选择辣度）" />
        <view class="spice-presets">
          <view class="preset" @click="applySpicePreset('')">不设置</view>
          <view class="preset" @click="applySpicePreset('不辣,微辣,中辣,特辣')">常用 4 档</view>
          <view class="preset" @click="applySpicePreset('微辣,中辣,特辣')">去掉不辣</view>
        </view>
        <text class="spice-hint">设置后，用户点餐时必须选择辣度；留空则无需选择。</text>
      </view>

      <button class="btn btn-primary btn-block" :disabled="saving" @click="createMenuItem">
        {{ saving ? '提交中...' : '提交菜品' }}
      </button>
    </view>

    <view v-if="activeTab === 'category'" class="card">
      <view class="list-header">
        <text class="section-title">分类管理</text>
        <text class="link" @click="reload">刷新</text>
      </view>
      <view v-if="loading" class="loading">
        <text>加载中...</text>
      </view>
      <view v-else class="admin-list">
        <view v-for="c in categories" :key="c.id" class="admin-row">
          <view class="admin-main">
            <text class="row-icon">{{ c.icon || '📁' }}</text>
            <view class="row-meta">
              <text class="row-title">{{ c.name }}</text>
              <text class="row-sub">排序 {{ c.sortOrder }} · {{ c.isActive ? '启用' : '停用' }}</text>
            </view>
          </view>
          <view class="row-actions">
            <text class="row-action" @click="openEditCategory(c)">编辑</text>
            <text class="row-action danger" @click="removeCategory(c)">删除</text>
          </view>
        </view>
      </view>
    </view>

    <view v-if="activeTab === 'menu'" class="card">
      <view class="list-header">
        <text class="section-title">菜品管理</text>
        <text class="link" @click="reload">刷新</text>
      </view>
      <view v-if="loadingMenu" class="loading">
        <text>加载中...</text>
      </view>
      <view v-else class="admin-list">
        <view v-for="m in menuItems" :key="m.id" class="admin-row">
          <view v-if="!m.imageUrl" class="thumb placeholder">
            <text class="thumb-emoji">🍽️</text>
          </view>
          <image v-else class="thumb" :src="m.imageUrl" mode="aspectFill"></image>
          <view class="row-meta grow">
            <text class="row-title">{{ m.name }}</text>
            <text class="row-sub">{{ m.categoryName }} · ¥{{ m.price }} · 排序 {{ m.sortOrder }}</text>
            <text class="row-sub"> {{ m.isAvailable ? '可售' : '停售' }} · {{ m.isRecommended ? '推荐' : '不推荐' }} · {{ m.isSpicy ? '辣' : '不辣' }}<text v-if="m.spiceOptions"> · 辣度选项：{{ m.spiceOptions }}</text></text>
          </view>
          <view class="row-actions">
            <text class="row-action" @click="openEditMenu(m)">编辑</text>
            <text class="row-action danger" @click="removeMenu(m)">删除</text>
          </view>
        </view>
      </view>
    </view>

    <view v-if="showEditCategory" class="modal-mask" @click="closeEditCategory">
      <view class="modal" @click.stop>
        <text class="modal-title">编辑分类</text>
        <view class="form-item">
          <text class="label">名称</text>
          <input class="input" v-model="editCategory.name" />
        </view>
        <view class="form-item">
          <text class="label">描述</text>
          <input class="input" v-model="editCategory.description" />
        </view>
        <view class="form-item">
          <text class="label">图标</text>
          <input class="input" v-model="editCategory.icon" />
        </view>
        <view class="form-item">
          <text class="label">排序</text>
          <input class="input" v-model="editCategory.sortOrder" type="number" />
        </view>
        <view class="switches">
          <label class="switch-item">
            <switch :checked="editCategory.isActive" @change="(e:any)=>(editCategory.isActive=e.detail.value)" color="#FF6B35" />
            <text class="switch-text">启用</text>
          </label>
        </view>
        <view class="modal-actions">
          <button class="btn btn-secondary" @click="closeEditCategory">取消</button>
          <button class="btn btn-primary" :disabled="saving" @click="saveCategoryEdit">保存</button>
        </view>
      </view>
    </view>

    <view v-if="showEditMenu" class="modal-mask" @click="closeEditMenu">
      <view class="modal" @click.stop>
        <text class="modal-title">编辑菜品</text>
        <view class="form-item">
          <text class="label">所属分类</text>
          <picker :range="categoryNames" :value="editMenuCategoryIndex" @change="onEditMenuCategoryChange">
            <view class="picker">
              <text>{{ categoryNames[editMenuCategoryIndex] || '请选择分类' }}</text>
            </view>
          </picker>
        </view>
        <view class="form-item">
          <text class="label">菜品图片</text>
          <view class="upload-row">
            <button class="btn btn-secondary" @click="chooseEditImage">选择图片</button>
            <text class="hint">{{ editMenu.imageUrl ? '已选择' : '未选择' }}</text>
          </view>
          <image v-if="editMenu.imageUrl" class="preview" :src="editMenu.imageUrl" mode="aspectFill"></image>
        </view>
        <view class="form-item">
          <text class="label">名称</text>
          <input class="input" v-model="editMenu.name" />
        </view>
        <view class="form-item">
          <text class="label">描述</text>
          <input class="input" v-model="editMenu.description" />
        </view>
        <view class="form-item">
          <text class="label">价格</text>
          <input class="input" v-model="editMenu.price" type="number" />
        </view>
        <view class="form-item">
          <text class="label">排序</text>
          <input class="input" v-model="editMenu.sortOrder" type="number" />
        </view>
        <view class="switches">
          <label class="switch-item">
            <switch :checked="editMenu.isAvailable" @change="(e:any)=>(editMenu.isAvailable=e.detail.value)" color="#FF6B35" />
            <text class="switch-text">可售</text>
          </label>
          <label class="switch-item">
            <switch :checked="editMenu.isRecommended" @change="(e:any)=>(editMenu.isRecommended=e.detail.value)" color="#FF6B35" />
            <text class="switch-text">推荐</text>
          </label>
          <label class="switch-item">
            <switch :checked="editMenu.isSpicy" @change="(e:any)=>(editMenu.isSpicy=e.detail.value)" color="#FF6B35" />
            <text class="switch-text">辣标签</text>
          </label>
        </view>
        <view class="form-item">
          <text class="label">辣度选项（可选）</text>
          <input class="input" v-model="editMenu.spiceOptions" />
          <view class="spice-presets">
            <view class="preset" @click="editMenu.spiceOptions = ''">不设置</view>
            <view class="preset" @click="editMenu.spiceOptions = '不辣,微辣,中辣,特辣'">常用 4 档</view>
            <view class="preset" @click="editMenu.spiceOptions = '微辣,中辣,特辣'">去掉不辣</view>
          </view>
        </view>
        <view class="modal-actions">
          <button class="btn btn-secondary" @click="closeEditMenu">取消</button>
          <button class="btn btn-primary" :disabled="saving" @click="saveMenuEdit">保存</button>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useUserStore } from '../../stores/user'
import { chatApi, menuApi, orderApi, reviewApi, couponApi, userApi, salesApi, tableApi, type ChatConversation, type ChatMessage, type Category, type MenuItem, type Order, type Review, type Coupon, type User, type SalesStat } from '../../api'
import { onLoad } from '@dcloudio/uni-app'
// @ts-ignore
import UQRCode from 'uqrcodejs'
import { onUnmounted } from 'vue'

const userStore = useUserStore()
const activeTab = ref<'home' | 'category' | 'menu' | 'order' | 'qrcode' | 'review' | 'coupon' | 'user' | 'sales' | 'chat'>('home')

const moduleTitle = computed(() => {
  if (activeTab.value === 'category') return '分类管理'
  if (activeTab.value === 'menu') return '菜品管理'
  if (activeTab.value === 'order') return '订单管理'
  if (activeTab.value === 'qrcode') return '桌码管理'
  return '后台管理'
})

const loading = ref(false)
const saving = ref(false)
const categories = ref<Category[]>([])
const menuItems = ref<MenuItem[]>([])
const loadingMenu = ref(false)
const categoryIndex = ref(0)
const loadingOrders = ref(false)
const activeOrders = ref<Order[]>([])
const qrcodeTableNumber = ref('')
const qrcodeSrc = ref('')
const qrCodes = ref<Array<{ id: number; tableNumber: string; qrContent: string; updatedAt: string; imageSrc?: string }>>([])
const loadingQrCodes = ref(false)
const loadingReviews = ref(false)
const allReviews = ref<Review[]>([])

// New State
const coupons = ref<Coupon[]>([])
const loadingCoupons = ref(false)
const couponForm = ref({ title: '', amount: '', minSpend: '', expireDays: '' })

const users = ref<User[]>([])
const loadingUsers = ref(false)

const salesStats = ref<SalesStat[]>([])
const loadingSales = ref(false)
const salesPeriod = ref('month')

const loadingChatConversations = ref(false)
const chatConversations = ref<ChatConversation[]>([])
const selectedChatUserId = ref<number>(0)
const selectedChatUsername = ref('')
const selectedChatAvatarUrl = ref<string>('')
const loadingAdminChat = ref(false)
const adminChatList = ref<ChatMessage[]>([])
const adminChatText = ref('')
const adminSending = ref(false)
const adminChatScrollIntoView = ref('')
let chatPollTimer: number | null = null

const categoryForm = ref({
  name: '',
  description: '',
  icon: '',
  sortOrder: '10'
})

const menuForm = ref({
  name: '',
  description: '',
  imageUrl: '',
  price: '0',
  categoryId: 0,
  isAvailable: true,
  isRecommended: false,
  isSpicy: false,
  spiceOptions: '',
  sortOrder: '10'
})

const categoryNames = computed(() => categories.value.map((c: Category) => `${c.icon || '📁'} ${c.name}`))
const emojiBank = ['🔥','🍚','🍢','🥤','🍰','🍜','🥟','🍖','🍟','🍺','🍷','☕️','🧋','🍛','🍱']

const guardAdmin = () => {
  userStore.initFromStorage()
  if (!userStore.isLoggedIn || userStore.username !== 'admin') {
    uni.showToast({ title: '无权限，请用 admin 登录', icon: 'none' })
    setTimeout(() => uni.navigateBack(), 1200)
    return false
  }
  return true
}

const goHome = () => {
  activeTab.value = 'home'
}

const openTab = (tab: any) => {
  if (tab === 'home') {
    goHome()
    return
  }
  if (activeTab.value === tab) {
    if (tab === 'order') loadOrders()
    else if (tab === 'menu') {
      loadCategories().then(() => {
        if (categories.value.length > 0 && !menuForm.value.categoryId) {
          menuForm.value.categoryId = categories.value[0].id
        }
        loadMenuItems()
      })
    }
    else if (tab === 'category') reload()
    else if (tab === 'qrcode') loadQrCodes()
    return
  }
  activeTab.value = tab
}

const statusText = (status: string) => {
  const map: any = {
    'Pending': '待支付',
    'Paid': '已完成',
    'Submitted': '新订单',
    'Preparing': '制作中',
    'Served': '已上菜',
    'Cancelled': '已取消'
  }
  return map[status] || status
}

const formatTime = (iso: string) => {
  const d = new Date(iso)
  return `${d.getHours().toString().padStart(2, '0')}:${d.getMinutes().toString().padStart(2, '0')}`
}

const loadOrders = async () => {
  if (!guardAdmin()) return
  loadingOrders.value = true
  try {
    // 实际项目中应有专门的 /orders/active 接口，这里暂时获取全部后前端过滤
    // 但 OrderController 目前只有 GetOrdersByUserId 和 GetAllOrders(admin)
    // 这里我们用 GetAllOrders (admin 权限)
    // 假设 orderApi.getAllOrders 存在 (实际上 index.ts 里还没加，我们需要加一个)
    // 临时方案：如果 api/index.ts 里没有 getAllOrders，我们可能需要去补
    // 检查一下 api/index.ts ... 发现没有 getAllOrders，只有 getOrdersByUserId
    // 我们先用 getOrdersByUserId(userStore.userId) 如果 admin 也是用户的话？不对，admin 应该能看到所有人的。
    // 我们需要给 api/index.ts 补一个 getAllOrders
    const res = await orderApi.getAllOrders()
    if (res.success && res.data) {
      activeOrders.value = res.data.filter((o: Order) => 
        ['Submitted', 'Preparing', 'Served'].includes(o.status)
      ).sort((a: Order, b: Order) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
    }
  } catch (e) {
    uni.showToast({ title: '加载订单失败', icon: 'none' })
  } finally {
    loadingOrders.value = false
  }
}

const updateOrderStatus = async (id: number, status: string) => {
  if (!guardAdmin()) return
  uni.showLoading({ title: '处理中' })
  try {
    const res = await orderApi.updateOrderStatus(id, status)
    if (res.success) {
      uni.showToast({ title: '已更新', icon: 'success' })
      await loadOrders()
    } else {
      uni.showToast({ title: res.message || '更新失败', icon: 'none' })
    }
  } catch {
    uni.showToast({ title: '操作失败', icon: 'none' })
  } finally {
    uni.hideLoading()
  }
}

const makeQrTempFile = async (content: string, canvasId: string, size: number) => {
  const qr = new UQRCode()
  qr.data = content
  qr.size = size
  qr.make()
  const ctx = uni.createCanvasContext(canvasId)
  qr.canvasContext = ctx
  qr.drawCanvas()
  return await new Promise<string>((resolve, reject) => {
    setTimeout(() => {
      uni.canvasToTempFilePath({
        canvasId,
        success: (res) => resolve(res.tempFilePath),
        fail: (err) => reject(err)
      })
    }, 300)
  })
}

const loadQrCodes = async () => {
  if (!guardAdmin()) return
  loadingQrCodes.value = true
  try {
    const res = await tableApi.adminGetQrCodes()
    if (res.success && res.data) {
      qrCodes.value = res.data.map((x) => ({ ...x, imageSrc: '' }))
      for (const c of qrCodes.value) {
        if (activeTab.value !== 'qrcode') break
        try {
          c.imageSrc = await makeQrTempFile(c.qrContent, 'qrcode_list', 160)
        } catch {
          c.imageSrc = ''
        }
      }
    }
  } finally {
    loadingQrCodes.value = false
  }
}

const generateQrcode = async () => {
  if (!guardAdmin()) return
  const tableNumber = qrcodeTableNumber.value.trim()
  if (!tableNumber) {
    uni.showToast({ title: '请输入桌号', icon: 'none' })
    return
  }
  saving.value = true
  qrcodeSrc.value = ''
  try {
    const res = await tableApi.adminUpsertQrCode({ tableNumber })
    if (!res.success || !res.data) {
      uni.showToast({ title: res.message || '保存失败', icon: 'none' })
      return
    }
    qrcodeSrc.value = await makeQrTempFile(res.data.qrContent, 'qrcode', 200)
    await loadQrCodes()
  } catch {
    uni.showToast({ title: '生成失败', icon: 'none' })
  } finally {
    saving.value = false
  }
}

const saveQrImage = (src: string) => {
  if (!src) return
  // @ts-ignore
  if (uni.saveImageToPhotosAlbum) {
    // @ts-ignore
    uni.saveImageToPhotosAlbum({
      filePath: src,
      success: () => uni.showToast({ title: '已保存', icon: 'success' }),
      fail: () => uni.showToast({ title: '保存失败', icon: 'none' })
    })
  } else {
    uni.showToast({ title: '请长按图片保存', icon: 'none' })
  }
}

const saveQrcode = () => {
  if (!qrcodeSrc.value) return
  saveQrImage(qrcodeSrc.value)
}

const audioCtx = uni.createInnerAudioContext()
audioCtx.src = 'https://down.ear0.com:3321/preview?soundid=37418&type=mp3' // 提示音素材

let pollTimer: any = null

const startPolling = () => {
  if (pollTimer) return
  pollTimer = setInterval(async () => {
    if (activeTab.value !== 'order') return
    await checkNewOrders()
  }, 10000)
}

const stopPolling = () => {
  if (pollTimer) {
    clearInterval(pollTimer)
    pollTimer = null
  }
}

const checkNewOrders = async () => {
  if (!guardAdmin()) return
  try {
    const res = await orderApi.getAllOrders()
    if (res.success && res.data) {
      const latestOrders = res.data.filter((o: Order) => 
        ['Submitted', 'Preparing', 'Served'].includes(o.status)
      ).sort((a: Order, b: Order) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
      
      // 检查是否有新订单 (比较ID或时间，这里简单比较数量或首个ID)
      if (latestOrders.length > activeOrders.value.length) {
         // 有新订单，播放提示音
         audioCtx.play()
         uni.showToast({ title: '您有新订单', icon: 'none' })
      } else if (latestOrders.length > 0 && activeOrders.value.length > 0) {
         if (latestOrders[0].id !== activeOrders.value[0].id) {
            audioCtx.play()
            uni.showToast({ title: '您有新订单', icon: 'none' })
         }
      }
      
      activeOrders.value = latestOrders
    }
  } catch {}
}

const loadReviews = async () => {
  if (!guardAdmin()) return
  loadingReviews.value = true
  try {
    const res = await reviewApi.getAllForAdmin()
    if (res.success && res.data) {
      allReviews.value = res.data
    }
  } catch {
    uni.showToast({ title: '加载评价失败', icon: 'none' })
  } finally {
    loadingReviews.value = false
  }
}

const deleteReview = async (id: number) => {
  if (!guardAdmin()) return
  uni.showModal({
    title: '确认删除',
    content: '确定要删除这条评价吗？',
    success: async (res) => {
      if (res.confirm) {
        try {
          const result = await reviewApi.delete(id)
          if (result.success) {
            uni.showToast({ title: '删除成功', icon: 'success' })
            await loadReviews()
          } else {
            uni.showToast({ title: result.message || '删除失败', icon: 'none' })
          }
        } catch {
          uni.showToast({ title: '删除失败', icon: 'none' })
        }
      }
    }
  })
}

const loadChatConversations = async () => {
  if (!guardAdmin()) return
  loadingChatConversations.value = true
  try {
    const res = await chatApi.adminGetConversations()
    if (res.success && res.data) chatConversations.value = res.data
  } finally {
    loadingChatConversations.value = false
  }
}

const loadAdminChat = async () => {
  if (!guardAdmin()) return
  if (!selectedChatUserId.value) return
  loadingAdminChat.value = true
  try {
    const res = await chatApi.adminGetChat(selectedChatUserId.value)
    if (res.success && res.data) {
      adminChatList.value = res.data
      const last = adminChatList.value[adminChatList.value.length - 1]
      adminChatScrollIntoView.value = last ? `admin-msg-${last.id}` : ''
    }
  } finally {
    loadingAdminChat.value = false
  }
}

const selectConversation = async (c: ChatConversation) => {
  selectedChatUserId.value = c.userId
  selectedChatUsername.value = c.username
  selectedChatAvatarUrl.value = c.avatarUrl || ''
  await loadAdminChat()
}

const adminSendChat = async () => {
  if (!guardAdmin()) return
  if (adminSending.value) return
  if (!selectedChatUserId.value) return
  const content = adminChatText.value.trim()
  if (!content) return
  adminSending.value = true
  try {
    const res = await chatApi.adminSend(selectedChatUserId.value, { content })
    if (res.success) {
      adminChatText.value = ''
      await loadAdminChat()
      await loadChatConversations()
    } else {
      uni.showToast({ title: res.message || '发送失败', icon: 'none' })
    }
  } catch {
    uni.showToast({ title: '发送失败', icon: 'none' })
  } finally {
    adminSending.value = false
  }
}

const startChatPolling = () => {
  stopChatPolling()
  chatPollTimer = setInterval(() => {
    if (activeTab.value !== 'chat') return
    loadChatConversations()
    if (selectedChatUserId.value) loadAdminChat()
  }, 4000) as unknown as number
}

const stopChatPolling = () => {
  if (chatPollTimer) {
    clearInterval(chatPollTimer)
    chatPollTimer = null
  }
}

watch(activeTab, (val) => {
  if (val === 'home') {
    stopPolling()
    stopChatPolling()
    return
  }
  if (val === 'order') {
    loadOrders()
    startPolling()
  } else {
    stopPolling()
    stopChatPolling()
    if (val === 'menu') {
      loadCategories().then(() => {
         if (categories.value.length > 0 && !menuForm.value.categoryId) {
           menuForm.value.categoryId = categories.value[0].id
         }
         loadMenuItems()
      })
    } else if (val === 'category') {
      reload()
    } else if (val === 'qrcode') {
      loadQrCodes()
    } else if (val === 'review') {
      loadReviews()
    } else if (val === 'coupon') {
      loadCoupons()
    } else if (val === 'user') {
      loadUsers()
    } else if (val === 'sales') {
      loadSales('month')
    } else if (val === 'chat') {
      loadChatConversations()
      startChatPolling()
    }
  }
})

// New Methods
const loadCoupons = async () => {
  if (!guardAdmin()) return
  loadingCoupons.value = true
  try {
    const res = await couponApi.getAllForAdmin()
    if (res.success && res.data) coupons.value = res.data
  } finally { loadingCoupons.value = false }
}

const createCoupon = async () => {
  if (!guardAdmin()) return
  if (!couponForm.value.title || !couponForm.value.amount) return uni.showToast({ title: '请填写完整', icon: 'none' })
  saving.value = true
  try {
    const res = await couponApi.create({
      title: couponForm.value.title,
      amount: Number(couponForm.value.amount),
      minSpend: Number(couponForm.value.minSpend || 0),
      expireDays: Number(couponForm.value.expireDays || 30)
    })
    if (res.success) {
      uni.showToast({ title: '已创建', icon: 'success' })
      couponForm.value = { title: '', amount: '', minSpend: '', expireDays: '' }
      loadCoupons()
    } else {
      uni.showToast({ title: res.message || '创建失败', icon: 'none' })
    }
  } finally { saving.value = false }
}

const deleteCoupon = async (c: Coupon) => {
  if (!guardAdmin()) return
  uni.showModal({
    title: '删除优惠券',
    content: '确定要删除吗？',
    success: async (res) => {
      if (res.confirm) {
        await couponApi.delete(c.id)
        loadCoupons()
      }
    }
  })
}

const distributeCoupon = async (c: Coupon) => {
  if (!guardAdmin()) return
  uni.showModal({
    title: '全员发放',
    content: `确定要将「${c.title}」发放给所有活跃用户吗？`,
    success: async (res) => {
      if (res.confirm) {
        uni.showLoading({ title: '发放中' })
        try {
          const r = await couponApi.distribute(c.id)
          if (r.success) uni.showToast({ title: r.message, icon: 'success' })
          else uni.showToast({ title: r.message || '发放失败', icon: 'none' })
        } finally { uni.hideLoading() }
      }
    }
  })
}

const loadUsers = async () => {
  if (!guardAdmin()) return
  loadingUsers.value = true
  try {
    const res = await userApi.getAll()
    if (res.success && res.data) users.value = res.data
  } finally { loadingUsers.value = false }
}

const toggleUserStatus = async (u: User) => {
  if (!guardAdmin()) return
  if (u.role === 'Admin') return uni.showToast({ title: '无法修改管理员状态', icon: 'none' })
  const newStatus = !u.isActive
  try {
    const res = await userApi.updateStatus(u.id, newStatus)
    if (res.success) {
      u.isActive = newStatus
      uni.showToast({ title: '已更新', icon: 'success' })
    }
  } catch {}
}

const loadSales = async (period: string) => {
  if (!guardAdmin()) return
  salesPeriod.value = period
  loadingSales.value = true
  try {
    const res = await salesApi.getStats(period)
    if (res.success && res.data) salesStats.value = res.data
  } finally { loadingSales.value = false }
}

// 页面卸载时停止轮询
onUnmounted(() => {
  stopPolling()
  stopChatPolling()
})

const loadCategories = async () => {
  try {
    const res = await menuApi.getCategoriesForAdmin()
    if (res.success && res.data) {
      categories.value = res.data.sort((a, b) => (a.sortOrder ?? 0) - (b.sortOrder ?? 0))
    }
  } catch {}
}

const loadMenuItems = async () => {
  loadingMenu.value = true
  try {
    const res = await menuApi.getAllMenuItemsForAdmin()
    if (res.success && res.data) {
      menuItems.value = res.data.sort((a, b) => (a.categoryId - b.categoryId) || ((a.sortOrder ?? 0) - (b.sortOrder ?? 0)))
    }
  } finally {
    loadingMenu.value = false
  }
}

const reload = async () => {
  if (!guardAdmin()) return
  loading.value = true
  try {
    await loadCategories()
    if (categories.value.length > 0) {
      categoryIndex.value = 0
      menuForm.value.categoryId = categories.value[0].id
    }
  } catch (e) {
    uni.showToast({ title: '加载分类失败', icon: 'none' })
  } finally {
    loading.value = false
  }
}

const onCategoryChange = (e: any) => {
  const idx = Number(e.detail.value)
  categoryIndex.value = idx
  const picked = categories.value[idx]
  if (picked) menuForm.value.categoryId = picked.id
}

const pickIcon = (icon: string) => {
  categoryForm.value.icon = icon
}

const chooseImage = () => {
  uni.chooseImage({
    count: 1,
    sizeType: ['compressed'],
    sourceType: ['album','camera'],
    success: async (res) => {
      const path = res.tempFilePaths[0]
      const token = uni.getStorageSync('token') || ''

      let baseUrl = 'https://your-api-domain.com/api'
      // #ifdef H5
      baseUrl = '/api'
      // #endif
      // #ifdef MP-WEIXIN
      baseUrl = 'http://localhost:5000/api'
      // #endif

      uni.uploadFile({
        url: `${baseUrl}/files/upload`,
        name: 'file',
        filePath: path,
        header: token ? { Authorization: `Bearer ${token}` } : {},
        success: (up) => {
          try {
            const data = JSON.parse(up.data)
            if (data.success && data.data?.url) {
              menuForm.value.imageUrl = data.data.url
              uni.showToast({ title: '已上传', icon: 'success' })
            } else {
              uni.showToast({ title: '上传失败', icon: 'none' })
            }
          } catch {
            uni.showToast({ title: '上传失败', icon: 'none' })
          }
        },
        fail: () => uni.showToast({ title: '上传失败', icon: 'none' })
      })
    }
  })
}

const createCategory = async () => {
  if (!guardAdmin()) return
  if (!categoryForm.value.name) {
    uni.showToast({ title: '请输入分类名称', icon: 'none' })
    return
  }
  saving.value = true
  try {
    const res = await menuApi.createCategory({
      name: categoryForm.value.name,
      description: categoryForm.value.description,
      icon: categoryForm.value.icon,
      sortOrder: Number(categoryForm.value.sortOrder || '0')
    })
    if (res.success) {
      uni.showToast({ title: '分类已创建', icon: 'success' })
      categoryForm.value = { name: '', description: '', icon: '', sortOrder: '10' }
      await reload()
      return
    }
    uni.showToast({ title: res.message || '创建失败', icon: 'none' })
  } catch (e: any) {
    uni.showToast({ title: '创建失败', icon: 'none' })
  } finally {
    saving.value = false
  }
}

const createMenuItem = async () => {
  if (!guardAdmin()) return
  if (!menuForm.value.categoryId) {
    uni.showToast({ title: '请选择分类', icon: 'none' })
    return
  }
  if (!menuForm.value.name) {
    uni.showToast({ title: '请输入菜品名称', icon: 'none' })
    return
  }
  saving.value = true
  try {
    const res = await menuApi.createMenuItem({
      name: menuForm.value.name,
      description: menuForm.value.description,
      imageUrl: menuForm.value.imageUrl,
      price: Number(menuForm.value.price || '0'),
      categoryId: Number(menuForm.value.categoryId),
      isAvailable: menuForm.value.isAvailable,
      isRecommended: menuForm.value.isRecommended,
      isSpicy: menuForm.value.isSpicy,
      spiceOptions: menuForm.value.spiceOptions,
      sortOrder: Number(menuForm.value.sortOrder || '0')
    })
    if (res.success) {
      uni.showToast({ title: '菜品已创建', icon: 'success' })
      menuForm.value = {
        name: '',
        description: '',
        imageUrl: '',
        price: '0',
        categoryId: menuForm.value.categoryId,
        isAvailable: true,
        isRecommended: false,
        isSpicy: false,
        spiceOptions: '',
        sortOrder: '10'
      }
      await reload()
      return
    }
    uni.showToast({ title: res.message || '创建失败', icon: 'none' })
  } catch (e) {
    uni.showToast({ title: '创建失败', icon: 'none' })
  } finally {
    saving.value = false
  }
}

const applySpicePreset = (val: string) => {
  menuForm.value.spiceOptions = val
  if (val) menuForm.value.isSpicy = true
}

const showEditCategory = ref(false)
const editCategory = ref({ id: 0, name: '', description: '', icon: '', sortOrder: '0', isActive: true })

const openEditCategory = (c: Category) => {
  showEditCategory.value = true
  editCategory.value = {
    id: c.id,
    name: c.name,
    description: c.description,
    icon: c.icon,
    sortOrder: String(c.sortOrder ?? 0),
    isActive: Boolean(c.isActive)
  }
}

const closeEditCategory = () => {
  showEditCategory.value = false
}

const saveCategoryEdit = async () => {
  if (!guardAdmin()) return
  if (!editCategory.value.id) return
  saving.value = true
  try {
    const res = await menuApi.updateCategory(editCategory.value.id, {
      name: editCategory.value.name,
      description: editCategory.value.description,
      icon: editCategory.value.icon,
      sortOrder: Number(editCategory.value.sortOrder || '0'),
      isActive: editCategory.value.isActive
    })
    if (res.success) {
      uni.showToast({ title: '已保存', icon: 'success' })
      closeEditCategory()
      await reload()
      return
    }
    uni.showToast({ title: res.message || '保存失败', icon: 'none' })
  } catch {
    uni.showToast({ title: '保存失败', icon: 'none' })
  } finally {
    saving.value = false
  }
}

const removeCategory = (c: Category) => {
  if (!guardAdmin()) return
  uni.showModal({
    title: '确认删除',
    content: `删除分类「${c.name}」？`,
    success: async (r) => {
      if (!r.confirm) return
      saving.value = true
      try {
        const res = await menuApi.deleteCategory(c.id)
        if (res.success) {
          uni.showToast({ title: '已删除', icon: 'success' })
          await reload()
          return
        }
        uni.showToast({ title: res.message || '删除失败', icon: 'none' })
      } catch {
        uni.showToast({ title: '删除失败', icon: 'none' })
      } finally {
        saving.value = false
      }
    }
  })
}

const showEditMenu = ref(false)
const editMenu = ref({
  id: 0,
  name: '',
  description: '',
  imageUrl: '',
  price: '0',
  categoryId: 0,
  isAvailable: true,
  isRecommended: false,
  isSpicy: false,
  spiceOptions: '',
  sortOrder: '0'
})
const editMenuCategoryIndex = ref(0)

const openEditMenu = (m: MenuItem) => {
  showEditMenu.value = true
  editMenu.value = {
    id: m.id,
    name: m.name,
    description: m.description,
    imageUrl: m.imageUrl,
    price: String(m.price ?? 0),
    categoryId: m.categoryId,
    isAvailable: Boolean(m.isAvailable),
    isRecommended: Boolean(m.isRecommended),
    isSpicy: Boolean(m.isSpicy),
    spiceOptions: m.spiceOptions || '',
    sortOrder: String(m.sortOrder ?? 0)
  }
  const idx = categories.value.findIndex((c) => c.id === m.categoryId)
  editMenuCategoryIndex.value = idx >= 0 ? idx : 0
}

const closeEditMenu = () => {
  showEditMenu.value = false
}

const onEditMenuCategoryChange = (e: any) => {
  const idx = Number(e.detail.value)
  editMenuCategoryIndex.value = idx
  const picked = categories.value[idx]
  if (picked) editMenu.value.categoryId = picked.id
}

const chooseEditImage = () => {
  uni.chooseImage({
    count: 1,
    sizeType: ['compressed'],
    sourceType: ['album','camera'],
    success: async (res) => {
      const path = res.tempFilePaths[0]
      const token = uni.getStorageSync('token') || ''

      let baseUrl = 'https://your-api-domain.com/api'
      // #ifdef H5
      baseUrl = '/api'
      // #endif
      // #ifdef MP-WEIXIN
      baseUrl = 'http://localhost:5000/api'
      // #endif

      uni.uploadFile({
        url: `${baseUrl}/files/upload`,
        name: 'file',
        filePath: path,
        header: token ? { Authorization: `Bearer ${token}` } : {},
        success: (up) => {
          try {
            const data = JSON.parse(up.data)
            if (data.success && data.data?.url) {
              editMenu.value.imageUrl = data.data.url
              uni.showToast({ title: '已上传', icon: 'success' })
            } else {
              uni.showToast({ title: '上传失败', icon: 'none' })
            }
          } catch {
            uni.showToast({ title: '上传失败', icon: 'none' })
          }
        },
        fail: () => uni.showToast({ title: '上传失败', icon: 'none' })
      })
    }
  })
}

const saveMenuEdit = async () => {
  if (!guardAdmin()) return
  if (!editMenu.value.id) return
  saving.value = true
  try {
    const res = await menuApi.updateMenuItem(editMenu.value.id, {
      name: editMenu.value.name,
      description: editMenu.value.description,
      imageUrl: editMenu.value.imageUrl,
      price: Number(editMenu.value.price || '0'),
      categoryId: Number(editMenu.value.categoryId),
      isAvailable: editMenu.value.isAvailable,
      isRecommended: editMenu.value.isRecommended,
      isSpicy: editMenu.value.isSpicy,
      spiceOptions: editMenu.value.spiceOptions,
      sortOrder: Number(editMenu.value.sortOrder || '0')
    })
    if (res.success) {
      uni.showToast({ title: '已保存', icon: 'success' })
      closeEditMenu()
      await reload()
      return
    }
    uni.showToast({ title: res.message || '保存失败', icon: 'none' })
  } catch {
    uni.showToast({ title: '保存失败', icon: 'none' })
  } finally {
    saving.value = false
  }
}

const removeMenu = (m: MenuItem) => {
  if (!guardAdmin()) return
  uni.showModal({
    title: '确认删除',
    content: `删除菜品「${m.name}」？`,
    success: async (r) => {
      if (!r.confirm) return
      saving.value = true
      try {
        const res = await menuApi.deleteMenuItem(m.id)
        if (res.success) {
          uni.showToast({ title: '已删除', icon: 'success' })
          await reload()
          return
        }
        uni.showToast({ title: res.message || '删除失败', icon: 'none' })
      } catch {
        uni.showToast({ title: '删除失败', icon: 'none' })
      } finally {
        saving.value = false
      }
    }
  })
}

onLoad((options: any) => {
  const tab = options?.tab
  if (!tab) return
  const allowed = ['category', 'menu', 'order', 'qrcode']
  if (allowed.includes(tab)) {
    activeTab.value = tab
  }
})

onMounted(async () => {
  if (!guardAdmin()) return
  if (activeTab.value === 'home') return
  if (activeTab.value === 'order') {
    await loadOrders()
    startPolling()
    return
  }
  if (activeTab.value === 'menu') {
    await loadCategories()
    if (categories.value.length > 0 && !menuForm.value.categoryId) {
      menuForm.value.categoryId = categories.value[0].id
    }
    await loadMenuItems()
    return
  }
  if (activeTab.value === 'review') {
    await loadReviews()
    return
  }
  if (activeTab.value === 'coupon') {
    await loadCoupons()
    return
  }
  if (activeTab.value === 'user') {
    await loadUsers()
    return
  }
  if (activeTab.value === 'sales') {
    await loadSales('month')
    return
  }
  if (activeTab.value === 'chat') {
    await loadChatConversations()
    startChatPolling()
    return
  }
  await reload()
})
</script>

<style scoped>
.admin-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding: 20rpx 30rpx;
}

.card {
  background: white;
  border-radius: 20rpx;
  padding: 30rpx;
  margin-bottom: 20rpx;
  box-shadow: 0 4rpx 15rpx rgba(0, 0, 0, 0.05);
}

.header {
  display: flex;
  flex-direction: column;
  gap: 10rpx;
}

.title {
  font-size: 36rpx;
  font-weight: bold;
  color: #333;
}

.subtitle {
  font-size: 26rpx;
  color: #999;
}

.tabs {
  display: flex;
  gap: 20rpx;
}

.admin-menu {
  display: flex;
  flex-direction: column;
}

.admin-menu .menu-item {
  padding: 24rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
  font-size: 28rpx;
  color: #333;
}

.admin-menu .menu-item:last-child {
  border-bottom: none;
}

.tab {
  flex: 1;
  text-align: center;
  padding: 18rpx 0;
  border-radius: 16rpx;
  border: 2rpx solid #E0E0E0;
  color: #666;
  font-weight: bold;
}

.tab.active {
  border-color: #FF6B35;
  background: #FFF5F0;
  color: #FF6B35;
}

.section-title {
  display: block;
  font-size: 30rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 20rpx;
}

.form-item {
  margin-bottom: 18rpx;
}

.label {
  display: block;
  font-size: 26rpx;
  color: #666;
  margin-bottom: 10rpx;
}

.input {
  width: 100%;
  height: 80rpx;
  padding: 0 20rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  font-size: 28rpx;
  background: white;
}

.icon-grid {
  margin-top: 12rpx;
  display: flex;
  flex-wrap: wrap;
  gap: 12rpx;
}

.icon-cell {
  width: 84rpx;
  height: 84rpx;
  border-radius: 16rpx;
  border: 2rpx solid #E0E0E0;
  background: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
}

.icon-cell.active {
  border-color: #FF6B35;
  background: #FFF5F0;
}

.icon-text {
  font-size: 34rpx;
}

.picker {
  height: 80rpx;
  padding: 0 20rpx;
  border: 2rpx solid #E0E0E0;
  border-radius: 15rpx;
  display: flex;
  align-items: center;
  color: #333;
}

.switches {
  display: flex;
  gap: 20rpx;
  margin: 10rpx 0 20rpx;
}

.switch-item {
  display: flex;
  align-items: center;
  gap: 10rpx;
}

.switch-text {
  font-size: 26rpx;
  color: #666;
}

.upload-row {
  display: flex;
  align-items: center;
  gap: 20rpx;
}
.qrcode-result {
  margin-top: 40rpx;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.qrcode-image {
  width: 400rpx;
  height: 400rpx;
  margin-bottom: 20rpx;
  border: 2rpx solid #eee;
}

.qrcode-canvas {
  width: 200px;
  height: 200px;
  margin-bottom: 20rpx;
}

.qrcode-hidden {
  position: absolute;
  left: -2000px;
  top: -2000px;
  width: 200px;
  height: 200px;
  opacity: 0;
}

.qrcode-list {
  margin-top: 24rpx;
}

.codes {
  display: flex;
  flex-direction: column;
  gap: 16rpx;
}

.code-row {
  display: flex;
  align-items: center;
  padding: 18rpx 0;
  border-bottom: 1rpx solid #f0f0f0;
}

.code-row:last-child {
  border-bottom: none;
}

.code-img {
  width: 120rpx;
  height: 120rpx;
  border-radius: 12rpx;
  border: 2rpx solid #eee;
}

.hint {
  color: #999;
}
.preview {
  width: 100%;
  height: 200rpx;
  border-radius: 15rpx;
  margin-top: 10rpx;
  background: #f7f7f7;
}

.order-list-section {
  padding-bottom: 50rpx;
}

.orders {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}

.order-card {
  border: 2rpx solid #f0f0f0;
  padding: 25rpx;
}

.order-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20rpx;
  padding-bottom: 15rpx;
  border-bottom: 1rpx solid #f5f5f5;
}

.table-tag {
  display: flex;
  align-items: center;
  gap: 10rpx;
}

.table-num {
  font-size: 30rpx;
  font-weight: bold;
  color: #333;
}

.people-count {
  font-size: 24rpx;
  color: #666;
  background: #f0f0f0;
  padding: 2rpx 10rpx;
  border-radius: 8rpx;
}

.order-status {
  font-size: 26rpx;
  font-weight: bold;
}

.order-status.Submitted { color: #FF6B35; }
.order-status.Preparing { color: #2196F3; }
.order-status.Served { color: #4CAF50; }

.order-items {
  margin-bottom: 20rpx;
}

.order-item {
  display: flex;
  align-items: center;
  margin-bottom: 10rpx;
  font-size: 28rpx;
  color: #333;
}

.item-name {
  flex: 1;
}

.item-qty {
  font-weight: bold;
  margin-left: 10rpx;
}

.item-remark, .item-spice {
  font-size: 24rpx;
  color: #999;
  margin-left: 10rpx;
}

.order-remark {
  background: #FFF9F0;
  padding: 10rpx 15rpx;
  border-radius: 8rpx;
  margin-bottom: 20rpx;
  font-size: 24rpx;
  color: #8B4500;
}

.order-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.order-time {
  font-size: 24rpx;
  color: #999;
}

.actions {
  display: flex;
  gap: 15rpx;
}

.btn-sm {
  font-size: 24rpx;
  height: 60rpx;
  line-height: 60rpx;
  padding: 0 25rpx;
}

.btn-success {
  background: #4CAF50;
  color: white;
  border: none;
}

.btn-outline {
  background: transparent;
  border: 2rpx solid #E0E0E0;
  color: #666;
}

.list-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20rpx;
}

.link {
  font-size: 26rpx;
  color: #FF6B35;
}

.loading {
  padding: 20rpx 0;
  color: #999;
}

.chips {
  display: flex;
  flex-wrap: wrap;
  gap: 14rpx;
}

.chip {
  display: flex;
  align-items: center;
  gap: 8rpx;
  padding: 12rpx 16rpx;
  background: #f7f7f7;
  border-radius: 999rpx;
}

.chip-icon {
  font-size: 28rpx;
}

.chip-text {
  font-size: 26rpx;
  color: #333;
}

.spice-presets {
  margin-top: 12rpx;
  display: flex;
  flex-wrap: wrap;
  gap: 12rpx;
}
.preset {
  padding: 10rpx 16rpx;
  border-radius: 999rpx;
  background: #f5f5f5;
  font-size: 24rpx;
  color: #333;
}
.spice-hint {
  display: block;
  margin-top: 10rpx;
  font-size: 24rpx;
  color: #999;
  line-height: 1.6;
}

.admin-list {
  display: flex;
  flex-direction: column;
  gap: 16rpx;
}
.admin-row {
  display: flex;
  align-items: center;
  gap: 16rpx;
  padding: 18rpx 20rpx;
  background: #f8f8f8;
  border-radius: 16rpx;
}
.admin-main {
  flex: 1;
  display: flex;
  align-items: center;
  gap: 14rpx;
}
.row-icon {
  font-size: 34rpx;
}
.row-meta {
  display: flex;
  flex-direction: column;
  gap: 6rpx;
}
.row-meta.grow {
  flex: 1;
}
.row-title {
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
}
.row-sub {
  font-size: 24rpx;
  color: #999;
  line-height: 1.6;
}
.row-actions {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 10rpx;
}
.row-action {
  font-size: 26rpx;
  color: #FF6B35;
}
.row-action.danger {
  color: #F44336;
}
.thumb {
  width: 90rpx;
  height: 90rpx;
  border-radius: 14rpx;
  background: #f0f0f0;
  flex-shrink: 0;
}
.thumb.placeholder {
  display: flex;
  align-items: center;
  justify-content: center;
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.2);
}
.thumb-emoji {
  font-size: 40rpx;
}

.modal-mask {
  position: fixed;
  left: 0;
  right: 0;
  top: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.45);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 30rpx;
  z-index: 999;
}
.modal {
  width: 100%;
  max-width: 650rpx;
  background: #fff;
  border-radius: 20rpx;
  padding: 30rpx;
}
.modal-title {
  display: block;
  font-size: 32rpx;
  font-weight: bold;
  color: #333;
  margin-bottom: 20rpx;
}
.review-list {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}

.review-row {
  display: flex;
  align-items: flex-start;
}

.review-stars {
  display: flex;
  gap: 4rpx;
  margin-bottom: 6rpx;
}

.star-icon {
  font-size: 24rpx;
  color: #FFD700;
}

.time {
  font-size: 22rpx;
  color: #aaa;
  margin-top: 6rpx;
}

.period-selector {
  display: flex;
  background: #f0f0f0;
  border-radius: 10rpx;
  padding: 4rpx;
}
.period-opt {
  padding: 6rpx 20rpx;
  font-size: 24rpx;
  color: #666;
  border-radius: 8rpx;
}
.period-opt.active {
  background: white;
  color: #FF6B35;
  font-weight: bold;
  box-shadow: 0 2rpx 6rpx rgba(0,0,0,0.1);
}
.chat-admin {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}
.admin-row.active {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.35);
}
.badge {
  min-width: 42rpx;
  height: 42rpx;
  border-radius: 21rpx;
  background: #FF6B35;
  color: #fff;
  font-size: 22rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 0 12rpx;
}
.conv-detail {
  background: #fff;
  border-radius: 18rpx;
  padding: 20rpx;
  border: 1rpx solid #f0f0f0;
}
.chat-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16rpx;
}
.chat-title {
  font-size: 28rpx;
  font-weight: bold;
  color: #333;
}
.chat-scroll {
  height: 700rpx;
}
.chat-list {
  display: flex;
  flex-direction: column;
  gap: 18rpx;
  padding-bottom: 20rpx;
}
.chat-row {
  display: flex;
  justify-content: flex-start;
  align-items: flex-end;
  gap: 14rpx;
}
.chat-row.me {
  justify-content: flex-end;
}
.avatar-wrap {
  width: 64rpx;
  height: 64rpx;
  border-radius: 50%;
  background: #FFF5F0;
  border: 4rpx solid rgba(255, 107, 53, 0.2);
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: hidden;
  flex-shrink: 0;
}
.avatar-img {
  width: 100%;
  height: 100%;
}
.avatar-emoji {
  font-size: 34rpx;
}
.bubble {
  max-width: 560rpx;
  background: #f5f5f5;
  border-radius: 18rpx;
  padding: 18rpx 20rpx;
}
.chat-row.me .bubble {
  background: #FFF5F0;
  border: 2rpx solid rgba(255, 107, 53, 0.25);
}
.bubble-text {
  display: block;
  font-size: 28rpx;
  color: #333;
  line-height: 1.6;
}
.bubble-time {
  display: block;
  margin-top: 10rpx;
  font-size: 22rpx;
  color: #999;
  text-align: right;
}
.chat-input {
  display: flex;
  align-items: center;
  gap: 16rpx;
  padding-top: 18rpx;
  border-top: 1rpx solid #f0f0f0;
}
.btn.disabled {
  opacity: 0.5;
  pointer-events: none;
}
.sales-summary {
  display: flex;
  justify-content: space-around;
  margin-bottom: 40rpx;
  background: linear-gradient(135deg, #FF6B35 0%, #FF9F43 100%);
  padding: 30rpx;
  border-radius: 20rpx;
  color: white;
}
.summary-item {
  display: flex;
  flex-direction: column;
  align-items: center;
}
.summary-val {
  font-size: 40rpx;
  font-weight: bold;
  margin-bottom: 10rpx;
}
.summary-label {
  font-size: 24rpx;
  opacity: 0.9;
}
.chart-list {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}
.stat-row {
  display: flex;
  align-items: center;
  gap: 20rpx;
}
.stat-date {
  font-size: 24rpx;
  color: #666;
  width: 150rpx;
}
.stat-bar-container {
  flex: 1;
  height: 20rpx;
  background: #f0f0f0;
  border-radius: 10rpx;
  overflow: hidden;
}
.stat-bar {
  height: 100%;
  background: #FF6B35;
  border-radius: 10rpx;
}
.stat-amount {
  font-size: 24rpx;
  font-weight: bold;
  width: 100rpx;
  text-align: right;
}
.divider {
  height: 2rpx;
  background: #eee;
  margin: 40rpx 0;
}
.role-tag {
  font-size: 20rpx;
  background: #FF6B35;
  color: white;
  padding: 2rpx 8rpx;
  border-radius: 6rpx;
  margin-left: 10rpx;
  font-weight: normal;
}
</style>
