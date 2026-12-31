/*
 * @Author: phil
 * @Date: 2025-06-23 20:11:18
 */
import { Result, Button } from 'antd';
import type { FC } from 'react';
import { useNavigate } from 'react-router';
import { useLocale } from '@/locales/index';

const NotFoundPage: FC = () => {
  const { formatMessage } = useLocale();
  const navigate = useNavigate();

  return (
    <Result
      status="404"
      title="404"
      subTitle={formatMessage({ id: 'global.tips.notfound' })}
      extra={
        <Button type="primary" onClick={() => navigate('/')}>
          {formatMessage({ id: 'global.tips.backHome' })}
        </Button>
      }
    />
  );
};

export default NotFoundPage;
