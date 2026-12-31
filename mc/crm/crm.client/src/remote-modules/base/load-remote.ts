/**
 * @module-federation/vite 远程模块在 load 完成前会通过 proxy 抛出 pending Promise。
 */

function isThenable(value: unknown): value is PromiseLike<unknown> {
  return value != null && typeof (value as PromiseLike<unknown>).then === 'function'
}

async function awaitThrown<T>(run: () => T): Promise<T> {
  try {
    return run()
  } catch (err) {
    if (isThenable(err)) {
      return (await err) as T
    }
    throw err
  }
}

async function readDefault(mod: unknown): Promise<unknown> {
  if (!mod || typeof mod !== 'object') return mod
  if (!('default' in mod)) return mod
  return awaitThrown(() => (mod as { default: unknown }).default)
}

export async function loadRemoteDefault<T>(request: () => Promise<unknown>): Promise<T> {
  let mod = await awaitThrown(request)
  let value = await readDefault(mod)

  for (let guard = 0; guard < 8; guard++) {
    if (isThenable(value)) {
      value = await value
      continue
    }

    const next = await readDefault(value)
    if (next !== value) {
      value = next
      continue
    }

    break
  }

  return value as T
}
