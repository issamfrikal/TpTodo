using Todo.Models;

namespace Todo.Service
{
    public interface ISessionManager
    {
        public void addSession(string key, object o, HttpContext context);
        public List<todo> DeserialiserSesssion(string key, HttpContext context);

    }
}
