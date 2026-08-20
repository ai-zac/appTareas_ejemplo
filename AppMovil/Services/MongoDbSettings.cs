using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppDeTareas.Services;

public class MongoDbSettings
{
#if ANDROID
    public const string ConnectionString = "mongodb://10.0.2.2:27017";
#else
     public const string ConnectionString = "mongodb://localhost:27017";
#endif
     public const string DatabaseName = "AppDeTareasDB";
}

