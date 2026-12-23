    namespace MyProject
{
    public class Users
    {
       
            //In C#, properties are written in PascalCase: FirstName. The data file stores the current names: if you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
            public string firstName { get; set; }
            //In C#, properties are written in PascalCase: LastName. The data file stores the current names: if you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
            public string lastName { get; set; }
            
            //In C#, properties are written in PascalCase: UserEmail. The data file stores the current names: if you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
            public string useremail { get; set; }
            //In C#, properties are written in PascalCase: Password. The data file stores the current names: if you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
            public string password { get; set; }
        //In C#, properties are written in PascalCase: Id. The data file stores the current names: if you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
        public int id { get; set; }

    }
}
