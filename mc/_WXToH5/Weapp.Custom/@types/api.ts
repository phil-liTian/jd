export interface BaseApiRes<T> {
  m: number
  e: string
  d: T
}

export interface CustomV3ApiRes<T> extends Omit<BaseApiRes<T>, 'd'> {
  d: {
    bizCode: number,
    msg: string,
    data: T
  }
}

export type ApiRes<T> = BaseApiRes<T> | CustomV3ApiRes<T>

/**
 * @describe:
 * @user: holmes
 * @date: 2023/3/13
 * @return:
 * @param T 请求入参
 * @param D 请求结果
 */
export type ApiFunction<T,D> = (data: T, config?: {noShowLoading? : boolean}) => Promise<ApiRes<D>>

