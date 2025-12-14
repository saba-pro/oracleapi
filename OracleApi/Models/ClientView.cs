using System;

namespace OracleApi.Models
{
    public class ClientView
    {
        public int Center_Id { get; set; }
        public int Client_Id { get; set; }
        public string Name { get; set; } = "";
        public int Branch_Id { get; set; }
        public string Branch_Name { get; set; } = "";
        public int Parent { get; set; }
        public int Nationality_Id { get; set; }
        public string Nat_Name { get; set; } = "";
        public int Section_Id { get; set; }
        public int Activit_Id { get; set; }
        public string Activ_Name { get; set; } = "";
        public int Document_Id { get; set; }
        public string Doc_Name { get; set; } = "";
        public int Legal_Id { get; set; }
        public string Leg_Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string Respons_Person { get; set; } = "";
        public string Post_Box { get; set; } = "";
        public string Telephon_No1 { get; set; } = "";
        public string Telephon_No2 { get; set; } = "";
        public string Mobil_No { get; set; } = "";
        public string Fax_Number { get; set; } = "";
        public string E_Mail { get; set; } = "";
        public DateTime? Date_Start_Activite { get; set; }
        public DateTime? Date_Legal { get; set; }
        public DateTime? Date_Activite_Finish { get; set; }
        public int Finish_Cauose { get; set; }
        public string Cauos_Name { get; set; } = "";
        public DateTime? InsDate { get; set; }
        public DateTime? RevDate { get; set; }
        public string UpdUser { get; set; } = "";
        public DateTime? UpdDate { get; set; }
        public int State_Id { get; set; }
        public int Division_Id { get; set; }
        public string SectionNam { get; set; } = "";
        public string Client_Old { get; set; } = "";
        public string IS_CENTER { get; set; } = null!;
    }
}
