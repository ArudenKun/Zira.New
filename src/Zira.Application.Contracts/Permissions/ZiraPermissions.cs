namespace Zira.Permissions;

public static class ZiraPermissions
{
    public const string GroupName = "Zira";

    public static class Books
    {
        public const string Default = GroupName + ".Books";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Workspaces
    {
        public const string Default = GroupName + ".Workspaces";
        public const string Management = Default + ".Management";

        public static class Resources
        {
            public const string Name = Default + ".Resources";
            public const string Edit = Name + ".Edit";
            public const string Delete = Name + ".Delete";
        }
    }

    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";
}
