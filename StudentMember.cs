using System;
using System.Collections.Generic;
using System.Text;

namespace oopTask
{
    internal class StudentMember : Member
    {
        public StudentMember(int id, string name, string phone) : base(id, name, phone )
        {
            this.BorrowedBooks = new Book[GetMaxBorrowLimit()];
        }
        public override int GetMaxBorrowLimit()
        {
            return 3;

        }
    }
}
