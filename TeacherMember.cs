using oopTask;
using System;

namespace oopTask
{
    internal class TeacherMember : Member
    {
        public TeacherMember(int id, string name, string phone) : base(id, name, phone)
        {
            BorrowedBooks = new Book[GetMaxBorrowLimit()];
        }

        public override int GetMaxBorrowLimit()
        {
            return 5;
        }
    }
}