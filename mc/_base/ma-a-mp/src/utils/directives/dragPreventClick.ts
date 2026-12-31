const dragPreventClickDirective = {
  mounted(el, binding) {
    let isDragging = false
    let isMouseDown = false
    let startX = 0
    let startY = 0

    const onMouseDown = (event) => {
      isDragging = false
      isMouseDown = true
      startX = event.clientX
      startY = event.clientY
    }

    const onMouseMove = (event) => {
      if (isMouseDown) {
        const dx = event.clientX - startX
        const dy = event.clientY - startY
        if (Math.abs(dx) > 5 || Math.abs(dy) > 5) {
          isDragging = true
          el.classList.add('dragging');
        }
        if (binding.value && typeof binding.value.update === 'function') {
          binding.value.update(isDragging)
        }
      }
    }

    const onMouseUp = () => {
      setTimeout(() => {
        isMouseDown = false
        isDragging = false
        el.classList.remove('dragging');
        if (binding.value && typeof binding.value.update === 'function') {
          binding.value.update(isDragging)
        }
      }, 0)
    }

    const onClick = (event) => {
      if (isDragging) {
        event.stopImmediatePropagation()
        event.preventDefault()
        isDragging = false
        el.classList.remove('dragging');
        if (binding.value && typeof binding.value.update === 'function') {
          binding.value.update(isDragging)
        }
      }
    }

    el.addEventListener('mousedown', onMouseDown)
    el.addEventListener('mousemove', onMouseMove)
    el.addEventListener('mouseup', onMouseUp)
    el.addEventListener('click', onClick)

    el._removeEventListeners = () => {
      el.removeEventListener('mousedown', onMouseDown)
      el.removeEventListener('mousemove', onMouseMove)
      el.removeEventListener('mouseup', onMouseUp)
      el.removeEventListener('click', onClick)
    }
  },
  unmounted(el) {
    if (el._removeEventListeners) {
      el._removeEventListeners()
    }
  },
}

export default dragPreventClickDirective
