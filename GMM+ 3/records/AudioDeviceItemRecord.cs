using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.records
{
    public record AudioDeviceItemRecord
    {
        public string? Id { get; }
        public string Name { get; }

        public AudioDeviceItemRecord(string? id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string ToString() => Name;
    }
}
