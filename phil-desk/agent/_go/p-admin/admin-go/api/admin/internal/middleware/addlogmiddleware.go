package middleware

import (
	"bytes"
	"io"
	"net/http"
	"time"

	"github.com/zeromicro/go-zero/core/logx"
)

type AddLogMiddleware struct{}

func NewAddLogMiddleware() *AddLogMiddleware {
	return &AddLogMiddleware{}
}

func (m *AddLogMiddleware) Handle(next http.HandlerFunc) http.HandlerFunc {
	return func(w http.ResponseWriter, r *http.Request) {
		// 仅当用户已登录时记录操作日志
		userName, ok := r.Context().Value("userName").(string)
		if !ok || userName == "" {
			next(w, r)
			return
		}

		start := time.Now()
		body, _ := io.ReadAll(r.Body)
		r.Body = io.NopCloser(bytes.NewBuffer(body))

		recorder := &responseRecorder{ResponseWriter: w, statusCode: http.StatusOK}
		next(recorder, r)

		logx.WithContext(r.Context()).Infof(
			"[%s] %s %s | status=%d | cost=%dms | user=%s | body=%s",
			r.Method, r.RequestURI, r.RemoteAddr,
			recorder.statusCode, time.Since(start).Milliseconds(),
			userName, string(body),
		)
	}
}

type responseRecorder struct {
	http.ResponseWriter
	statusCode int
}

func (r *responseRecorder) WriteHeader(code int) {
	r.statusCode = code
	r.ResponseWriter.WriteHeader(code)
}
