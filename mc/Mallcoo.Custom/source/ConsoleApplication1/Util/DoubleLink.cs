using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Util
{
    /// <summary>
    /// 双向链表
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ListNode<T>
    {
        public T Data { get; set; }

        public ListNode<T> Next { get; set; }

        public ListNode<T> Prev { get; set; }

        public ListNode(T val, ListNode<T> prev, ListNode<T> next)
        {
            this.Data = val;
            this.Next = next;
            this.Prev = prev;
        }
    }

    public class DoubleLink<T>
    {
        // 表头
        private readonly ListNode<T> _linkHead;
        // 节点个数
        private int _size;
        public DoubleLink()
        {
            _linkHead = new ListNode<T>(default(T), null, null);
            _linkHead.Next = _linkHead;
            _linkHead.Prev = _linkHead;
            _size = 0;
        }
        public int GetSize() => _size;
        public bool IsEmpty() => (_size == 0);

        //通过索引查找
        private ListNode<T> GetNode(int index)
        {
            if (index < 0 || index >= _size)
            {
                throw new IndexOutOfRangeException("索引溢出或者链表为空");
            }
            if (index < _size / 2)// 正向查找
            {
                ListNode<T> node = _linkHead.Next;
                for (int i = 0; i < index; i++)
                {
                    node = node.Next;
                }
                return node;
            }
            ListNode<T> rnode = _linkHead.Prev;
            for (int i = 0; i < _size - index - 1; i++)
            {
                rnode = rnode.Prev;
            }
            return rnode;
        }

        public T Get(int index) => GetNode(index).Data;
        public T GetFirst() => GetNode(0).Data;
        public T GetLast() => GetNode(_size - 1).Data;

        // 将节点插入到第index位置之前
        public void Insert(int index, T t)
        {
            if(_size < 1 || index>=_size)
            {
                throw new Exception("没有可插入的点或者索引溢出了");
            }
            if(index == 0)
            {
                Append(index,t);
            }
            else
            {
                ListNode<T> inode = GetNode(index);
                ListNode<T> tnode = new ListNode<T>(t, inode.Prev, inode);
                inode.Prev.Next = tnode;
                inode.Prev = tnode;
                _size++;
            }
        }
        //追加到index位置之后
        public void Append(int index, T t)
        {
            ListNode<T> inode;
            if (index == 0)
                inode = _linkHead;
            else
            {
                index = index - 1;
                if (index < 0)
                    throw new IndexOutOfRangeException("位置不存在");
                inode = GetNode(index);
            }
            ListNode<T> tnode = new ListNode<T>(t, inode, inode.Next);
            inode.Next.Prev = tnode;
            inode.Next = tnode;
            _size++;
        }

        public void Del(int index)
        {
            ListNode<T> inode = GetNode(index);
            inode.Prev.Next = inode.Next;
            inode.Next.Prev = inode.Prev;
            _size--;
        }

        public void DelFirst() => Del(0);
        public void DelLast() => Del(_size - 1);


    }
}
