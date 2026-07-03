declare module 'uqrcodejs' {
  export default class UQRCode {
    data: string
    size: number
    canvasContext: UniApp.CanvasContext
    make(): void
    drawCanvas(): void
  }
}
