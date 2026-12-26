namespace Fable.Import

open Fable.Core
open Fable.Core.JS

module Axios =
    type AxiosHttpBasicAuth =
        abstract username: string with get, set
        abstract password: string with get, set

    and AxiosProxyAuthConfig =
        abstract username: string with get, set
        abstract password: string with get, set

    and AxiosProxyConfig =
        abstract host: string with get, set
        abstract port: int with get, set
        abstract auth: AxiosProxyAuthConfig option with get, set

    and AxiosXHRConfigBase<'T, 'U> =
        abstract baseURL: string option with get, set
        abstract headers: obj option with get, set
        abstract ``params``: obj option with get, set
        abstract paramsSerializer: (obj -> string) option with get, set
        abstract timeout: float option with get, set
        abstract withCredentials: bool option with get, set
        abstract auth: AxiosHttpBasicAuth option with get, set
        abstract responseType: string option with get, set
        abstract xsrfCookieName: string option with get, set
        abstract xsrfHeaderName: string option with get, set
        abstract transformRequest: U2<('T -> 'U), ('T -> 'U)> option with get, set
        abstract transformResponse: ('T -> 'U) option with get, set
        abstract proxy: U2<AxiosProxyConfig, bool> option with get, set

    and AxiosXHRConfig<'T, 'U> =
        inherit AxiosXHRConfigBase<'T, 'U>
        abstract url: string with get, set
        abstract ``method``: string option with get, set
        abstract data: 'T option with get, set

    and AxiosXHR<'T, 'U> =
        abstract data: 'T with get, set
        abstract status: float with get, set
        abstract statusText: string with get, set
        abstract headers: obj with get, set
        abstract config: AxiosXHRConfig<'T, 'U> with get, set

    and Interceptor =
        abstract request: RequestInterceptor with get, set
        abstract response: ResponseInterceptor with get, set

    and InterceptorId = float

    and RequestInterceptor =
        abstract ``use``: fulfilledFn: (AxiosXHRConfig<'T, 'U> -> AxiosXHRConfig<'T, 'U>) -> InterceptorId

        abstract ``use``:
            fulfilledFn: (AxiosXHRConfig<'T, 'U> -> AxiosXHRConfig<'T, 'U>) * rejectedFn: (obj -> obj) -> InterceptorId

        abstract eject: interceptorId: InterceptorId -> unit

    and ResponseInterceptor =
        abstract ``use``: fulfilledFn: (AxiosXHR<'T, 'U> -> AxiosXHR<'T, 'U>) -> InterceptorId

        abstract ``use``:
            fulfilledFn: (AxiosXHR<'T, 'U> -> AxiosXHR<'T, 'U>) * rejectedFn: (obj -> obj) -> InterceptorId

        abstract eject: interceptorId: InterceptorId -> unit

    and AxiosInstance =
        abstract interceptors: Interceptor with get, set

        [<Emit("$0($1...)")>]
        abstract Invoke: config: AxiosXHRConfig<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>

        [<Emit("new $0($1...)")>]
        abstract Create: config: AxiosXHRConfig<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>

        abstract request: config: AxiosXHRConfig<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> *
            U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> *
            U2<'T3, Promise<AxiosXHR<'T3, 'U3>>> *
            U2<'T4, Promise<AxiosXHR<'T4, 'U4>>> *
            U2<'T5, Promise<AxiosXHR<'T5, 'U5>>> *
            U2<'T6, Promise<AxiosXHR<'T6, 'U6>>> *
            U2<'T7, Promise<AxiosXHR<'T7, 'U7>>> *
            U2<'T8, Promise<AxiosXHR<'T8, 'U8>>> *
            U2<'T9, Promise<AxiosXHR<'T9, 'U9>>> *
            U2<'T10, Promise<AxiosXHR<'T10, 'U10>>> ->
                Promise<
                    AxiosXHR<'T1, 'U1> *
                    AxiosXHR<'T2, 'U2> *
                    AxiosXHR<'T3, 'U3> *
                    AxiosXHR<'T4, 'U4> *
                    AxiosXHR<'T5, 'U5> *
                    AxiosXHR<'T6, 'U6> *
                    AxiosXHR<'T7, 'U7> *
                    AxiosXHR<'T8, 'U8> *
                    AxiosXHR<'T9, 'U9> *
                    AxiosXHR<'T10, 'U10>
                 >

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> *
            U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> *
            U2<'T3, Promise<AxiosXHR<'T3, 'U3>>> *
            U2<'T4, Promise<AxiosXHR<'T4, 'U4>>> *
            U2<'T5, Promise<AxiosXHR<'T5, 'U5>>> *
            U2<'T6, Promise<AxiosXHR<'T6, 'U6>>> *
            U2<'T7, Promise<AxiosXHR<'T7, 'U7>>> *
            U2<'T8, Promise<AxiosXHR<'T8, 'U8>>> *
            U2<'T9, Promise<AxiosXHR<'T9, 'U9>>> ->
                Promise<
                    AxiosXHR<'T1, 'U1> *
                    AxiosXHR<'T2, 'U2> *
                    AxiosXHR<'T3, 'U3> *
                    AxiosXHR<'T4, 'U4> *
                    AxiosXHR<'T5, 'U5> *
                    AxiosXHR<'T6, 'U6> *
                    AxiosXHR<'T7, 'U7> *
                    AxiosXHR<'T8, 'U8> *
                    AxiosXHR<'T9, 'U9>
                 >

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> *
            U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> *
            U2<'T3, Promise<AxiosXHR<'T3, 'U3>>> *
            U2<'T4, Promise<AxiosXHR<'T4, 'U4>>> *
            U2<'T5, Promise<AxiosXHR<'T5, 'U5>>> *
            U2<'T6, Promise<AxiosXHR<'T6, 'U6>>> *
            U2<'T7, Promise<AxiosXHR<'T7, 'U7>>> *
            U2<'T8, Promise<AxiosXHR<'T8, 'U8>>> ->
                Promise<
                    AxiosXHR<'T1, 'U1> *
                    AxiosXHR<'T2, 'U2> *
                    AxiosXHR<'T3, 'U3> *
                    AxiosXHR<'T4, 'U4> *
                    AxiosXHR<'T5, 'U5> *
                    AxiosXHR<'T6, 'U6> *
                    AxiosXHR<'T7, 'U7> *
                    AxiosXHR<'T8, 'U8>
                 >

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> *
            U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> *
            U2<'T3, Promise<AxiosXHR<'T3, 'U3>>> *
            U2<'T4, Promise<AxiosXHR<'T4, 'U4>>> *
            U2<'T5, Promise<AxiosXHR<'T5, 'U5>>> *
            U2<'T6, Promise<AxiosXHR<'T6, 'U6>>> *
            U2<'T7, Promise<AxiosXHR<'T7, 'U7>>> ->
                Promise<
                    AxiosXHR<'T1, 'U1> *
                    AxiosXHR<'T2, 'U2> *
                    AxiosXHR<'T3, 'U3> *
                    AxiosXHR<'T4, 'U4> *
                    AxiosXHR<'T5, 'U5> *
                    AxiosXHR<'T6, 'U6> *
                    AxiosXHR<'T7, 'U7>
                 >

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> *
            U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> *
            U2<'T3, Promise<AxiosXHR<'T3, 'U3>>> *
            U2<'T4, Promise<AxiosXHR<'T4, 'U4>>> *
            U2<'T5, Promise<AxiosXHR<'T5, 'U5>>> *
            U2<'T6, Promise<AxiosXHR<'T6, 'U6>>> ->
                Promise<
                    AxiosXHR<'T1, 'U1> *
                    AxiosXHR<'T2, 'U2> *
                    AxiosXHR<'T3, 'U3> *
                    AxiosXHR<'T4, 'U4> *
                    AxiosXHR<'T5, 'U5> *
                    AxiosXHR<'T6, 'U6>
                 >

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> *
            U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> *
            U2<'T3, Promise<AxiosXHR<'T3, 'U3>>> *
            U2<'T4, Promise<AxiosXHR<'T4, 'U4>>> *
            U2<'T5, Promise<AxiosXHR<'T5, 'U5>>> ->
                Promise<
                    AxiosXHR<'T1, 'U1> *
                    AxiosXHR<'T2, 'U2> *
                    AxiosXHR<'T3, 'U3> *
                    AxiosXHR<'T4, 'U4> *
                    AxiosXHR<'T5, 'U5>
                 >

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> *
            U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> *
            U2<'T3, Promise<AxiosXHR<'T3, 'U3>>> *
            U2<'T4, Promise<AxiosXHR<'T4, 'U4>>> ->
                Promise<AxiosXHR<'T1, 'U1> * AxiosXHR<'T2, 'U2> * AxiosXHR<'T3, 'U3> * AxiosXHR<'T4, 'U4>>

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> *
            U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> *
            U2<'T3, Promise<AxiosXHR<'T3, 'U3>>> ->
                Promise<AxiosXHR<'T1, 'U1> * AxiosXHR<'T2, 'U2> * AxiosXHR<'T3, 'U3>>

        abstract all:
            values: U2<'T1, Promise<AxiosXHR<'T1, 'U1>>> * U2<'T2, Promise<AxiosXHR<'T2, 'U2>>> ->
                Promise<AxiosXHR<'T1, 'U1> * AxiosXHR<'T2, 'U2>>

        abstract spread: fn: ('T1 -> 'T2 -> 'U) -> ('T1 * 'T2 -> 'U)
        abstract get: url: string * ?config: AxiosXHRConfigBase<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>
        abstract delete: url: string * ?config: AxiosXHRConfigBase<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>
        abstract head: url: string * ?config: AxiosXHRConfigBase<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>
        abstract post: url: string * ?data: obj * ?config: AxiosXHRConfigBase<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>
        abstract put: url: string * ?data: obj * ?config: AxiosXHRConfigBase<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>
        abstract patch: url: string * ?data: obj * ?config: AxiosXHRConfigBase<'T, 'U> -> Promise<AxiosXHR<'T, 'U>>

    and AxiosStatic =
        inherit AxiosInstance
        abstract create: config: AxiosXHRConfigBase<'T, 'U> -> AxiosInstance




type Globals =
    [<Global>]
    static member axios
        with get (): Axios.AxiosStatic = failwith "JS only"
        and set (v: Axios.AxiosStatic): unit = failwith "JS only"
