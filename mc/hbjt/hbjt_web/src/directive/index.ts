import { Permission } from '@/utils/permission';
import { Debounce } from './debounce';

export default function directive(app: any) {
  app.directive('permission', Permission);
  app.directive('debounce', Debounce);
}
