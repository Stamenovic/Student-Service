using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grupica5.Serialization
{

    

    public interface ISerializable
    {
        string[] ToCSV();

        void FromCSV(string[] values);
    }


}