// Environment configuration
export const config = {
  // Base URL for API requests
  baseUrl: process.env.NODE_ENV === 'development' 
    ? 'http://127.0.0.1:5001/api' 
    : 'https://api.easyorder.com/api',
    
  // Timeout for requests (ms)
  timeout: 10000,
  
  // Header key for auth token
  tokenHeader: 'Authorization',
  
  // Storage key for auth token
  tokenKey: 'token'
}

// #ifdef MP-WEIXIN
// 注意：真机调试或局域网预览时，请将 localhost 替换为您电脑的局域网 IP (例如 http://192.168.1.5:5000/api)
// 并在微信开发者工具中勾选 "不校验合法域名"
config.baseUrl = 'http://127.0.0.1:5001/api'
// #endif
