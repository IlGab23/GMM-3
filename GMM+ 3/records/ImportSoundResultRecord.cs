using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.records
{
    public record ImportSoundResultRecord
    {
        public string? ErrorMessage { get; set; }
        public bool IsSuccess => ErrorMessage == null;
        public string? soundFileName;

        public ImportSoundResultRecord(string? errorMessage, string? fileName)
        {
            ErrorMessage = errorMessage;
            soundFileName = fileName;
        }
    }

    public static class ImportSoundResultRecords
    {
        public static ImportSoundResultRecord MAX_FILE_SIZE_EXCEEDED = new ImportSoundResultRecord("Il file non può superare i 2MB", null);
        public static ImportSoundResultRecord CAN_NOT_READ_FILE = new ImportSoundResultRecord("Errore durante la lettura del file", null);
        public static ImportSoundResultRecord MAX_SOUND_DURATION_EXCEEDED = new ImportSoundResultRecord("Il file non può superare i 250 millisecondi (1/4 secondo)", null);
        public static ImportSoundResultRecord FILE_NAME_ALREADY_EXISTS = new ImportSoundResultRecord("Il file è stato già importato, oppure il nome è uguale a uno già importato", null);


    }
}
