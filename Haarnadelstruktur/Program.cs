using System.Diagnostics.Tracing;

namespace Haarnadelstruktur;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Geben Sie eine Struktur ein");
        string DNA_Sequence = Console.ReadLine();
        string dna_to_rna_sequence(string dnaSequence)
        {
            List <char> allowed_bases = new List<char>{'A','T','C','G'};
            string rnaSequence = "";
            foreach (var dna_base in dnaSequence)
            {
                if (allowed_bases.Contains(dna_base))
                {
                    if (dna_base == 'T')
                    {
                        //rnaSequence = rnaSequence + 'U';
                        rnaSequence += 'U';
                    }
                    else
                    {
                        rnaSequence += dna_base;
                    }
                   
                }
            }

            return rnaSequence;
        }
        

        string complementary_strang(string initial_strang)
        {
            string complement= "";
            Dictionary<char, char> complementary_asscociations = new Dictionary<char, char>()
            {
                { 'A', 'U' },
                { 'U', 'A' },
                { 'G', 'C' },
                { 'C', 'G' }
            };
            foreach (var rna_base in initial_strang)
            {
                char complementary_baes = complementary_asscociations[rna_base];
                complement += complementary_baes;
            }

            return complement;
        }
        string ReverseString(string srtVariable)
        {
            return new string(srtVariable.Reverse().ToArray());
        }
        int longest_hairpin_structure(string rna_sequence)
        {
            int gefunden = 0;// Variable zum Speichern der längsten Haarnadelstruktur
            for (int search_len = 2; search_len < rna_sequence.Length; search_len++)
            {
                
                for (int i = 0; i < rna_sequence.Length; i++)
                {
                    
                  string search_sequence=rna_sequence.Substring(i,search_len); 
                  string complementary_search_sequence = complementary_strang(search_sequence);
                  string reverse_complementary_search_sequence = ReverseString(complementary_search_sequence);
                  // zu tun: nach der reverse complementary search sequence in dem string rna sequnce suchen
                  //wenn ein string gefunen wurde, mit break aus der inneren for-schleife rausgehen und search_len um 1 erhöhen
                  
                  bool isComplementaryStrandInSequence = false;

                  if (i+search_len>=rna_sequence.Length)
                  {
                      break;
                  }
                  if (rna_sequence.IndexOf(reverse_complementary_search_sequence) <= 0)
                  {
                     
                  }
                  else
                  {
                      gefunden = search_len;
                  }
                  
                }
            }
            return gefunden;
        }
        int RNA_Sequence = longest_hairpin_structure(DNA_Sequence);

        Console.WriteLine(RNA_Sequence);
       
       
    }
}