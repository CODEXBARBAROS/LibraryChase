using CrazyMusicians.Models;

namespace CrazyMusicians.Services
{
    public interface IMusicianService
    {
        List<Musician> GetAllMusicians();
        Musician? GetMusicianById(int id);
        List<Musician> SearchMusicians(string? searchTerm);
        Musician CreateMusician(CreateMusicianDto musicianDto);
        Musician? UpdateMusician(int id, UpdateMusicianDto musicianDto);
        Musician? PatchMusician(int id, PatchMusicianDto musicianDto);
        bool DeleteMusician(int id);
    }

    public class MusicianService : IMusicianService
    {
        private static List<Musician> _musicians = new List<Musician>
        {
            new Musician { Id = 1, Name = "Ahmet Çalgı", Profession = "Famous Instrument Player", FunFact = "He always plays wrong notes, but very entertainingly" },
            new Musician { Id = 2, Name = "Zeynep Melodi", Profession = "Popular Melody Writer", FunFact = "She misunderstands lyrics but they become very popular" },
            new Musician { Id = 3, Name = "Cemil Akor", Profession = "Crazy Accordionist", FunFact = "He often changes chords, but he's surprisingly talented" },
            new Musician { Id = 4, Name = "Fatma Nota", Profession = "Surprise Note Producer", FunFact = "She prepares constant surprises while producing notes" },
            new Musician { Id = 5, Name = "Hasan Ritim", Profession = "Rhythm Monster", FunFact = "He makes every rhythm in his own style, never sleeps but is funny" },
            new Musician { Id = 6, Name = "Elif Armoni", Profession = "Harmony Master", FunFact = "She often plays harmonies wrong, but very creatively" },
            new Musician { Id = 7, Name = "Ali Perde", Profession = "Curtain Performer", FunFact = "He plays every curtain differently, always surprising" },
            new Musician { Id = 8, Name = "Ayşe Rezonans", Profession = "Resonance Expert", FunFact = "She's an expert on resonance, but sometimes sounds very noisy" },
            new Musician { Id = 9, Name = "Murat Ton", Profession = "Tone Enthusiast", FunFact = "Differences in tones are sometimes funny, but quite interesting" },
            new Musician { Id = 10, Name = "Selin Akor", Profession = "Chord Magician", FunFact = "She sometimes creates a magical atmosphere when changing chords" }
        };

        private static int _nextId = 11;

        public List<Musician> GetAllMusicians()
        {
            return _musicians.ToList();
        }

        public Musician? GetMusicianById(int id)
        {
            return _musicians.FirstOrDefault(m => m.Id == id);
        }

        public List<Musician> SearchMusicians(string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return _musicians.ToList();

            var lowerSearchTerm = searchTerm.ToLower();
            return _musicians.Where(m => 
                m.Name.ToLower().Contains(lowerSearchTerm) ||
                m.Profession.ToLower().Contains(lowerSearchTerm) ||
                m.FunFact.ToLower().Contains(lowerSearchTerm)
            ).ToList();
        }

        public Musician CreateMusician(CreateMusicianDto musicianDto)
        {
            var musician = new Musician
            {
                Id = _nextId++,
                Name = musicianDto.Name,
                Profession = musicianDto.Profession,
                FunFact = musicianDto.FunFact
            };

            _musicians.Add(musician);
            return musician;
        }

        public Musician? UpdateMusician(int id, UpdateMusicianDto musicianDto)
        {
            var musician = _musicians.FirstOrDefault(m => m.Id == id);
            if (musician == null)
                return null;

            musician.Name = musicianDto.Name;
            musician.Profession = musicianDto.Profession;
            musician.FunFact = musicianDto.FunFact;

            return musician;
        }

        public Musician? PatchMusician(int id, PatchMusicianDto musicianDto)
        {
            var musician = _musicians.FirstOrDefault(m => m.Id == id);
            if (musician == null)
                return null;

            if (!string.IsNullOrWhiteSpace(musicianDto.Name))
                musician.Name = musicianDto.Name;

            if (!string.IsNullOrWhiteSpace(musicianDto.Profession))
                musician.Profession = musicianDto.Profession;

            if (!string.IsNullOrWhiteSpace(musicianDto.FunFact))
                musician.FunFact = musicianDto.FunFact;

            return musician;
        }

        public bool DeleteMusician(int id)
        {
            var musician = _musicians.FirstOrDefault(m => m.Id == id);
            if (musician == null)
                return false;

            _musicians.Remove(musician);
            return true;
        }
    }
}
