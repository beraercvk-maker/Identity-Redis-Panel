

namespace Identity.Models
{
    public class RoleAssignListModel
    {
        public string RoleId { get; set; }
        public string Name { get; set; }
        public bool HasRole { get; set; } // Checkbox işaretli mi değil mi?
    }

    public class RoleAssignSendModel
    {
        public List<RoleAssignListModel> Roles { get; set; }
        public string UserId { get; set; } // Hangi kullanıcıya rol atayacağımızı bilmek için 
    }
}

