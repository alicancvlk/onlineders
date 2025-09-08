let _handler = null

export function registerErrorModal(handler) {
  _handler = handler
}

export function showErrorDetailsModal(data) {
  if (typeof _handler === 'function') {
    _handler(data)
  }
}


