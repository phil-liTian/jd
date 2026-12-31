package com.jd.mallcoo.tuan.common.utils;

import java.net.InetAddress;
import java.time.LocalDateTime;
import java.util.Random;
import java.util.concurrent.ThreadLocalRandom;

public class ProcessHelper {
    private static int runId;

    static {
        try {
            LocalDateTime now = LocalDateTime.now();
            int initTime = now.getHour() * 60 * 60 + now.getMinute() * 60 + now.getSecond();
            int processId = getProcessId();
            String hostname = InetAddress.getLocalHost().getHostName();
            InetAddress localaddr = InetAddress.getByName(hostname);
            int serverIP = localaddr.hashCode();
            runId = serverIP + processId + initTime;
        } catch (Exception e) {
            runId = ThreadLocalRandom.current().nextInt();
        }
    }

    public static int getRunId() {
        return runId;
    }

    private static int getProcessId() {
        String processName = java.lang.management.ManagementFactory.getRuntimeMXBean().getName();
        if (processName != null && processName.contains("@")) {
            try {
                return Integer.parseInt(processName.split("@")[0]);
            } catch (NumberFormatException e) {
                return new Random().nextInt(65536);
            }
        }
        return new Random().nextInt(65536);
    }
}
