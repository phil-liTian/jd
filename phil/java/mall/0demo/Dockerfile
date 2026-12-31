FROM eclipse-temurin:17-jre
WORKDIR /app
COPY target/java-learning-demo-1.0-SNAPSHOT-spring.jar /app/app.jar
USER 10001:10001
EXPOSE 8080
ENTRYPOINT ["java", "-Dfile.encoding=UTF-8", "-Dcsp.sentinel.log.dir=/tmp/sentinel-logs", "-Dloader.main=com.phil.learning.day30.MiniServiceMain", "-cp", "/app/app.jar", "org.springframework.boot.loader.launch.PropertiesLauncher"]
CMD ["user"]
