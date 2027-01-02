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
        public static ImportSoundResultRecord MAX_FILE_SIZE_EXCEEDED = new("Error_Sound_MaxFileSize", null);
        public static ImportSoundResultRecord CAN_NOT_READ_FILE = new("Error_Sound_CannotRead", null);
        public static ImportSoundResultRecord MAX_SOUND_DURATION_EXCEEDED = new("Error_Sound_MaxDuration", null);
        public static ImportSoundResultRecord FILE_NAME_ALREADY_EXISTS = new("Error_Sound_AlreadyExists", null);

    }
}
