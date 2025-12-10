using System.Collections.Generic;
using System.Text.Json;
using Todo.Models;

namespace Todo.Service
{
    public class SessionManager:ISessionManager
    {
        public void addSession(string key , object o,HttpContext context)
        {
            String serialize = JsonSerializer.Serialize(o);
            context.Session.SetString(key, serialize);
        }
      public List<todo> DeserialiserSesssion(string key,HttpContext context)

        {
            var value = context.Session.GetString(key);
            List<todo> model = null;
            if (value != null)
            {
                model = JsonSerializer.Deserialize<List<todo>>(value);
            }
            return model;
            
        }
       /* public List<todo> RecupererSesssion(string key, HttpContext context);
        {
            var value = context.Session.GetString(Key);
        }*/
    }
}
