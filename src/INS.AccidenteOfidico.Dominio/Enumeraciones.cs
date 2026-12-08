namespace INS.AccidenteOfidico.Dominio;

public enum GrupoAnimal { Serpiente, Escorpion, Arana }

/// <summary>G1 a G5 para serpientes. Bajo a MuyAlto para escorpiones y arañas.</summary>
public enum NivelRiesgo { G1, G2, G3, G4, G5, Bajo, Moderado, Alto, MuyAlto }

public enum TipoAntiveneno { Polivalente, Anticrotalico, Anticoral, Antiescorpionico, Antiloxoscelico }

public enum CategoriaPregunta { Prevencion, Emergencia, Identificacion, Tratamiento }

public enum NivelAviso { Urgente, Media, Info }
