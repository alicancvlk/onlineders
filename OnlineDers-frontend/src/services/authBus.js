let _logoutHandler = null

export function registerLogout(handler) {
  _logoutHandler = handler
}

export function emitLogout(silent = true) {
  if (typeof _logoutHandler === 'function') {
    _logoutHandler(!!silent)
  }
}


