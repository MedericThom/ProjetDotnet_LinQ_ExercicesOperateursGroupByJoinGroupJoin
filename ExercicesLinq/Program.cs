using Domain;
using static System.Net.Mime.MediaTypeNames;
using System.Drawing;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace ExercicesLinq;

internal class Program
{
    static void Main(string[] args)
    {
        DataContext dc = new DataContext();

        //5 Opérateurs « GroupBy », « Join » et « GroupJoin » 
        //Exercice 5.1
        //Donner pour chaque section, le résultat maximum(« Max_Result ») obtenu par les
        //étudiants.


        // var result = dc.Students
        //.GroupBy(s => s.Section_ID) // expression lambda, fonction anonyme, je classe les section par groupe GROUPBY = CREE des groupes
        //.Select(g => new            // Nouvel objet anonyme avec propriétés                                  SELECT = TRANSFORME chaque groupe
        //{ 
        //    Section = g.Key,       //Propriété Section recevant la clé du groupe donc 1 Section = une clé de groupe
        //    Max_Result = g.Max(s => s.Year_Result) //Propriété Max_Result recevant le resultat max de l'année de chaque groupe
        //});

        // foreach ( var r in result )   // foreach sur new sequence appelé 'r'
        // {
        //     Console.WriteLine($"Section {r.Section} - Max: {r.Max_Result}");
        // }


        //Exercice 5.2
        //Donner pour toutes les sections commençant par 10, le résultat annuel moyen
        //(« AVGResult ») obtenu par les étudiants. 

        //var result10 = dc.Students
        //    .Where(s => s.Section_ID.ToString().StartsWith("10"))
        //    .GroupBy(s => s.Section_ID)
        //    .Select(g => new
        //    {
        //        Section = g.Key,
        //        AVG_Result = g.Average(x => x.Year_Result)
        //    });

        //foreach (var r in result10)
        //{
        //    Console.WriteLine($"Résultat annuel moyen des section commençant par 10: \n{r.Section} => {r.AVG_Result}");
        //}


        //Exercice 5.3
        //Donner le résultat moyen(« AVGResult ») et le mois en chiffre(« BirthMonth »)
        //pour les étudiants né le même mois entre 1970 et 1985.

        //var AVGResult = dc.Students
        //    .Where(s => s.BirthDate.Year >= 1970 && s.BirthDate.Year <= 1985)
        //    .GroupBy(s => s.BirthDate.Month)
        //    .Select(g => new
        //    {
        //        BirthMonth = g.Key,
        //        AVG_Result = g.Average(x => x.BirthDate.Month)
        //    });

        //foreach (var r in AVGResult)
        //{
        //    Console.WriteLine($"Résultat moyen des étudiant né au mois de {r.BirthMonth} (mois en chiffre) entre 1970 et 1985 => {r.AVG_Result}");
        //}


        //Exercice 5.4
        //Donner pour toutes les sections qui compte plus de 3 étudiants,
        //la moyenne des résultats annuels(« AVGResult »).

        //var avgYearResult = dc.Students
        //    .GroupBy(s => s.Section_ID)
        //    .Where(g => g.Count() >= 3)
        //    .Select(g => new
        //    {
        //        Section = g.Key,
        //        AVGResult = g.Average(x => x.Year_Result)
        //    });

        //foreach (var r in avgYearResult)
        //{
        //    Console.WriteLine($"Moyenne des résultats annuels de la section {r.Section} (comptant plus de 3 étudiants) => {r.AVGResult}");
        //}


        //Exercice 5.5
        //Pour chaque cours, donner le nom du professeur responsable
        //ainsi que la section dont le professeur fait partie.


        //var result = dc.Professors
        //    .Join(dc.Courses,
        //    p => p.Professor_ID,
        //    c => c.Professor_ID,
        //    (p,c) => new
        //    {
        //        NomCours = c.Course_Name,
        //        NomProfesseur = p.Professor_Name,
        //        NomSection = p.Section_ID

        //    });

        //foreach (var r in result)
        //{
        //    Console.WriteLine($"Cours : {r.NomCours} | Professeur responsable : M./Mme {r.NomProfesseur} | Section du professeur : {r.NomSection}");

        //}


        //Exercice
        //5.6 Pour chaque section, DONNER l’id, le nom et le nom de son délégué.
        //Classer les sections dans l’ordre inverse des id de section. 

        //var result = dc.Sections
        //    .Join(dc.Students,
        //    se => se.Delegate_ID,
        //    st => st.Student_ID,
        //    (se, st) => new
        //    {
        //        IDSection = se.Section_ID,
        //        NomSection = se.Section_Name,
        //        NomDeleguate = st.First_Name + " " + st.Last_Name
        //    })
        //    .OrderByDescending(x => x.IDSection);


        //foreach (var r in result)
        //{
        //    Console.WriteLine($"ID de la section : {r.IDSection} => Nom de la section : {r.NomSection} | Nom de son délégué : {r.NomDeleguate}");
        //}

        //Exercice 5.7
        //Pour toutes les sections,DONNER le nom des professeurs qui en sont membres
        //Section_ID - Section_Name : -
        //        Professor_Name1 - -
        //Professor_Name2

        //var result = dc.Sections
        //    .GroupJoin(dc.Professors,
        //        s => s.Section_ID,
        //        p => p.Section_ID,
        //        (s, profs) => new
        //        {
        //            SectionID = s.Section_ID,
        //            SectionName = s.Section_Name,
        //            ProfessorName = profs.Select(p => new { 
        //                FirstName = p.Professor_Name,
        //                LastName = p.Professor_Surname
        //            })
        //        });

        //foreach (var r in result)
        //{
        //    Console.WriteLine($"{r.SectionID} - {r.SectionName}");

        //    foreach (var p in r.ProfessorName)

        //    {
        //        Console.WriteLine($"{p.FirstName} {p.LastName}");
        //    }

        //}


        //Exercice 5.8
        //Même objectif que la question 5.7, mais seules les sections comportant au moins
        //un professeur doivent être reprises.  


        //var result = dc.Sections
        //    .GroupJoin(dc.Professors,
        //        s => s.Section_ID,
        //        p => p.Section_ID,
        //        (s, profs) => new
        //        {
        //            s.Section_ID,
        //            s.Section_Name,
        //            Professors = profs
        //        })
        //    .Where(x => x.Professors.Any());

        //foreach (var r in result)
        //{
        //    Console.WriteLine($"{r.Section_ID} - {r.Section_Name}");
        //}


        //Exercice 5.9
        //Donner à chaque étudiant ayant obtenu un résultat annuel supérieur ou égal à 12
        //son grade en fonction de son résultat annuel et sur base de la table grade. La liste doit être
        //classée dans l’ordre alphabétique des grades attribués.

        //var result = dc.Students
        //    .Where(s => s.Year_Result >= 12)
        //    .Select(s => new
        //    {
        //        s.Last_Name,
        //        s.Year_Result,
        //        Grade = dc.Grades
        //            .First(g => s.Year_Result >= g.Lower_Bound && s.Year_Result <= g.Upper_Bound)
        //            .GradeName
        //    })
        //    .OrderBy(x => x.Grade);

        //foreach (var r in result)
        //{
        //    Console.WriteLine($"{r.Last_Name} - {r.Year_Result} - Grade: {r.Grade}");
        //}


        //Exercice 5.10
        //Donner la liste des professeurs et la section à laquelle ils se rapportent ainsi que
        //le(s) cour(s)(nom du cours et crédits) dont le professeur est responsable.La liste est triée
        //par ordre décroissant des crédits attribués à un cours.

        //var result = dc.Professors
        //    .Join(dc.Courses,
        //        p => p.Professor_ID,
        //        c => c.Professor_ID,
        //        (p, c) => new
        //        {
        //            Professor = p.Professor_Name,
        //            p.Section_ID,
        //            c.Course_Name,
        //            c.Course_Ects
        //        })
        //    .OrderByDescending(x => x.Course_Ects);

        //foreach (var r in result)
        //{
        //    Console.WriteLine($"{r.Professor} - {r.Course_Name} ({r.Course_Ects} ECTS)");
        //}

        //Exercice 5.11
        //Donner pour chaque professeur son id et le total des crédits ECTS
        //(« ECTSTOT ») qui lui sont attribués. La liste proposée est triée par ordre décroissant de la
        //somme des crédits alloués.

        var result = dc.Professors
            .GroupJoin(dc.Courses,
                p => p.Professor_ID,
                c => c.Professor_ID,
                (p, courses) => new
                {
                    p.Professor_ID,
                    ECTSTOT = courses.Sum(c => c.Course_Ects)
                })
            .OrderByDescending(x => x.ECTSTOT);

        foreach (var r in result)
        {
            Console.WriteLine($"Prof {r.Professor_ID} - Total ECTS: {r.ECTSTOT}");
        }

    }
}
