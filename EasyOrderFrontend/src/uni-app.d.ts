declare module '@dcloudio/uni-app' {
  export function onShow(cb: () => void): void
  export function onLoad(cb: (query?: Record<string, any>) => void): void
  export function onReady(cb: () => void): void
  export function onHide(cb: () => void): void
  export function onUnload(cb: () => void): void
}

