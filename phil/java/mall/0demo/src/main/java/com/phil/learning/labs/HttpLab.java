package com.phil.learning.labs;

import com.sun.net.httpserver.HttpServer;
import com.sun.net.httpserver.HttpExchange;
import java.io.IOException;
import java.net.*;
import java.net.http.*;
import java.nio.charset.StandardCharsets;
import java.time.Duration;
import java.util.concurrent.*;

/** 有明确关闭边界的本地 HTTP 服务，默认仅监听 loopback。 */
public final class HttpLab implements AutoCloseable {
    public interface Handler { void handle(HttpExchange exchange) throws Exception; }
    private final HttpServer server;
    private final ExecutorService pool = Executors.newFixedThreadPool(4);
    public HttpLab(int port, Handler handler) throws IOException {
        server = HttpServer.create(new InetSocketAddress(LabSupport.env("BIND_ADDRESS", "127.0.0.1"), port), 0);
        server.createContext("/", exchange -> {
            try { handler.handle(exchange); }
            catch (Exception e) {
                System.err.println("HTTP业务异常：" + e);
                try { reply(exchange, 500, "internal error"); } catch (IOException ignored) { }
            } finally { exchange.close(); }
        });
        server.setExecutor(pool); server.start();
    }
    public String url() { return "http://127.0.0.1:" + server.getAddress().getPort(); }
    public static void reply(HttpExchange e, int status, String text) throws IOException {
        byte[] bytes = text.getBytes(StandardCharsets.UTF_8);
        e.getResponseHeaders().set("Content-Type", "text/plain; charset=UTF-8");
        e.sendResponseHeaders(status, bytes.length); e.getResponseBody().write(bytes);
    }
    public static HttpResponse<String> request(String url, String method, String body, String trace, String token) throws Exception {
        var b = HttpRequest.newBuilder(URI.create(url)).timeout(Duration.ofSeconds(5))
                .header("X-Trace-Id", trace).header("Authorization", token);
        b.method(method, body == null ? HttpRequest.BodyPublishers.noBody() : HttpRequest.BodyPublishers.ofString(body));
        return HttpClient.newBuilder().connectTimeout(Duration.ofSeconds(2)).build()
                .send(b.build(), HttpResponse.BodyHandlers.ofString(StandardCharsets.UTF_8));
    }
    @Override public void close() {
        server.stop(0); pool.shutdownNow();
        try { if (!pool.awaitTermination(5, TimeUnit.SECONDS)) throw new IllegalStateException("HTTP线程未退出"); }
        catch (InterruptedException e) { Thread.currentThread().interrupt(); throw new IllegalStateException(e); }
    }
}
