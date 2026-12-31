package com.jd.mallcoo.cardvoucher.mp.repository.info;

/**
 * 数据已经存在异常
 * 对应 C#: DataExistException
 */
public class DataExistException extends RuntimeException {

    /**
     * 默认构造函数
     */
    public DataExistException() {
        super();
    }

    /**
     * 构造函数
     *
     * @param message 异常信息
     */
    public DataExistException(String message) {
        super(message);
    }

    /**
     * 构造函数
     *
     * @param message 异常信息
     * @param cause 原始异常
     */
    public DataExistException(String message, Throwable cause) {
        super(message, cause);
    }
}
