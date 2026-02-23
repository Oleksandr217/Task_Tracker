using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Entities
{
    public class TodoTask
    {
        private readonly int _id;
        private string _title;
        private string _description;
        private bool _completed;

        public int Id
        {
            get { return _id; }
        }
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }
        public bool Completed
        {
            get { return _completed; }
            set { _completed = value; }
        }
    }
}
