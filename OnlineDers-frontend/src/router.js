let navigatorRef = null

export function setNavigator(navigateFn) {
  navigatorRef = navigateFn
}

export function navigate(to, options) {
  if (navigatorRef) navigatorRef(to, options)
}


