using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrestaYa.Developer.Model
{
    [Table ("Clients")]
    public class ClientModel
    {
        //Attibutes with getters and setters
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_client { get; set; } = 0;
        public string ssn { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public decimal qualification { get; set; } = 0;

        // Constructor with parameters
        public ClientModel(string ssn, string name, string phone, string email, decimal qualification)
        {
            this.ssn = ssn;
            this.name = name;
            this.phone = phone;
            this.email = email;
            this.qualification = qualification;
        }
        //Empty constructor
        public ClientModel() { }
    }
}
