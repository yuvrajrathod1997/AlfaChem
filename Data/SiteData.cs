using AlfaChemMVC.Models;

namespace AlfaChemMVC.Data
{
    // All data is in-memory. Category list and product rows are taken from the live site alfachemlaboratories.com
    public static class SiteData
    {
        public const string CompanyName = "Alfa Chem Laboratories";
        public const string Address = "Umbergaon Industrial Park, C-201, Dehri Road, Umargam, Gujarat 396171";
        public const string Phone1 = "+91 93231 80068";
        public const string Phone2 = "+91 81540 77847";
        public const string Email = "alfachemlab10cr@gmail.com";
        public const string MapEmbed = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3745.333288814779!2d72.7573718!3d20.161843899999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3be72b2bcffa8d6f%3A0x5ef47f23d5444e3e!2sALFA%20CHEM%20LABORATORIES!5e0!3m2!1sen!2sin!4v1752054318707";
        public const string LiveImg = "https://alfachemlaboratories.com/Images/";

        public static readonly string[] Certifications =
        {
            LiveImg + "Certification/9001-2015.png",
            LiveImg + "Certification/14001-2015.png",
            LiveImg + "Certification/uk-cert.png"
        };

        public static readonly List<ProductCategory> Categories = BuildCategories();

        public static ProductCategory? FindBySlug(string slug) =>
            Categories.FirstOrDefault(c => string.Equals(c.Slug, slug, StringComparison.OrdinalIgnoreCase));

        public static string Slugify(string name)
        {
            var s = name.ToLowerInvariant()
                .Replace("&", "and").Replace("–", "-").Replace("’", "").Replace("'", "")
                .Replace("(", "").Replace(")", "").Replace(",", "").Replace("/", "-");
            var chars = s.Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray();
            var slug = new string(chars);
            while (slug.Contains("--")) slug = slug.Replace("--", "-");
            return slug.Trim('-');
        }

        private static ProductCategory C(string name, string group, string? image = null) =>
            new ProductCategory { Name = name, Slug = Slugify(name), Group = group, Image = image };

        private static List<ProductCategory> BuildCategories()
        {
            var list = new List<ProductCategory>
            {
                C("AAS Standard Solutions", "Standards", LiveImg + "Chemicals/aassollution.jpg"),
                C("Acid Halides", "Organics", LiveImg + "Chemicals/Acid Halides.jpg"),
                C("Acids Organic", "Organics", LiveImg + "Chemicals/Acids Organic.jpg"),
                C("Acids-Inorganic", "Inorganics"),
                C("Acrylic Monomer", "Organics", LiveImg + "Chemicals/amides chemical.jpg"),
                C("Adsorption Indicators", "Indicators"),
                C("Agarose", "Bio"),
                C("Alcohols", "Solvents"),
                C("Aldehydes", "Organics"),
                C("Alkyl Halides", "Organics"),
                C("Allyl Halides", "Organics", LiveImg + "Chemicals/allkyl halides.jpg"),
                C("Amides", "Organics"),
                C("Amines & Amine Salts", "Organics"),
                C("Amino Acids & Derivatives", "Bio"),
                C("Ammonium Salts", "Inorganics"),
                C("Aryl Halides", "Organics"),
                C("Biological Stains and Dyes", "Stains"),
                C("Buffer Solutions", "Buffers"),
                C("Buffer Solutions – NIST Traceable", "Buffers"),
                C("Buffer Substances", "Buffers"),
                C("Buffer Tablets", "Buffers"),
                C("Carbohydrates", "Bio", LiveImg + "Chemicals/Carbohydrates.webp"),
                C("Cerium Salts", "Inorganics"),
                C("Cesium Salts", "Inorganics"),
                C("Clinical Diagnostic Reagents", "Diagnostics"),
                C("Column & Thin Layer Chromatographic Reagent", "Chromatography"),
                C("Complexometric Indicators", "Indicators"),
                C("Concentrate Volumetric Solutions (CVS) – Ampoule", "Standards"),
                C("Concentrated Volumetric Solutions (CVS – NIST Traceable)", "Standards"),
                C("Conductivity Standards", "Standards"),
                C("Culture Media Additives", "Bio"),
                C("Custom Synthesis", "Services"),
                C("Cyanides", "Inorganics"),
                C("Disinfectants & Cleaning Solutions", "Reagents"),
                C("Dry Solvents", "Solvents"),
                C("Enzymes", "Bio"),
                C("Esters", "Organics"),
                C("Fatty Acids and Alcohols", "Organics"),
                C("Gas Chromatography Solvents (GC Solvents)", "Chromatography"),
                C("GC-HS Solvents", "Chromatography"),
                C("Good’s Buffer (Biological Buffers)", "Buffers"),
                C("High Purity Acids, Trace Metal Acids", "Inorganics"),
                C("High Purity Solvents", "Solvents"),
                C("Histology Fixatives", "Stains"),
                C("HPLC Buffer Salts", "Chromatography"),
                C("HPLC, Spectroscopy Grade Solvents", "Chromatography"),
                C("Hydrazides", "Organics"),
                C("IC Standards (Ion Chromatography Standards)", "Standards"),
                C("ICP Standard Solutions", "Standards"),
                C("Inorganic Bases", "Inorganics"),
                C("Inorganic Phosphates", "Inorganics"),
                C("Inorganic Salts", "Inorganics"),
                C("Ion Pairing Reagents for HPLC", "Chromatography"),
                C("Ketones", "Organics"),
                C("LC-MS Solvents", "Chromatography"),
                C("Lithium Salts", "Inorganics"),
                C("Mercury Salts", "Inorganics"),
                C("Metallic Salts (Metal Salts)", "Inorganics"),
                C("Metals", "Inorganics"),
                C("Nitro Compounds", "Organics"),
                C("Nucleosides, Nucleotides & DNA", "Bio"),
                C("Organic Phosphates", "Organics"),
                C("Organic Reagent Solutions", "Reagents"),
                C("Oxide", "Inorganics"),
                C("Oximes", "Organics"),
                C("Peroxides", "Inorganics"),
                C("pH Indicator Papers", "Indicators"),
                C("pH Indicator Solutions", "Indicators"),
                C("pH Indicators (Solid)", "Indicators"),
                C("Phenols and Derivatives", "Organics"),
                C("Platinum-Cobalt Color Standards (APHA)", "Standards"),
                C("Proteins and Protein Derivatives", "Bio"),
                C("Pyridines", "Organics"),
                C("Wax & Oils", "Organics"),
                C("Quaternary Ammonium Compounds", "Organics"),
                C("Reagent for Organic Chemistry", "Reagents"),
                C("Reagents & Solutions According to USP", "Reagents"),
                C("Reagents for Microscopy", "Stains"),
                C("Reagents for Molecular Biology", "Bio"),
                C("Redox Indicators", "Indicators"),
                C("Solutions for Hematology and Histology", "Stains"),
                C("Staining Kit", "Stains"),
                C("Staining Solutions", "Stains"),
                C("Surfactants / Detergent", "Reagents"),
                C("TLC Spray Reagents", "Chromatography"),
                C("Triazoles", "Organics"),
                C("Vitamins", "Bio"),
                C("Volumetric Solutions – Ready to Use", "Standards"),
            };

            // ---- Product rows taken from the live site ----
            var aas = list.First(c => c.Name == "AAS Standard Solutions");
            aas.Items = AasItems();

            var stains = list.First(c => c.Name == "Biological Stains and Dyes");
            stains.Items = StainItems();

            return list;
        }

        private static ProductItem A(string metal, string sym, string acid) => new ProductItem
        {
            Name = $"{metal} AAS STANDARD SOLUTION 1000 mg/L {sym} IN DILUTED {acid} traceable to NIST",
            UnNo = acid == "HCl" ? "1789" : acid == "HNO3" ? "3264" : acid == "H2SO4" ? "2796" : "-",
            Imco = acid == "H2O" ? "-" : "8",
            CasNo = "NA",
            Packaging = "125 ml, 500 ml"
        };

        private static List<ProductItem> AasItems() => new()
        {
            A("ALUMINIUM","Al","HCl"), A("ALUMINIUM","Al","HNO3"),
            A("ANTIMONY","Sb","HCl"),
            A("ARSENIC","As","HCl"), A("ARSENIC","As","HNO3"),
            A("BARIUM","Ba","HCl"), A("BARIUM","Ba","HNO3"),
            A("BISMUTH","Bi","HNO3"),
            A("BORON","B","H2O"),
            A("CADMIUM","Cd","HCl"), A("CADMIUM","Cd","HNO3"),
            A("CALCIUM","Ca","HCl"), A("CALCIUM","Ca","HNO3"),
            A("CESIUM","Cs","HNO3"),
            A("CHROMIUM","Cr","HCl"), A("CHROMIUM","Cr","HNO3"),
            A("COBALT","Co","HCl"), A("COBALT","Co","HNO3"),
            A("COPPER","Cu","HCl"), A("COPPER","Cu","HNO3"),
            A("IRON","Fe","HCl"), A("IRON","Fe","HNO3"),
            A("LEAD","Pb","HNO3"),
            A("LITHIUM","Li","HNO3"),
            A("MAGNESIUM","Mg","HCl"), A("MAGNESIUM","Mg","HNO3"),
            A("MANGANESE","Mn","HCl"), A("MANGANESE","Mn","HNO3"),
            A("MERCURY","Hg","HNO3"),
            A("NICKEL","Ni","HNO3"),
            A("PALLADIUM","Pd","HCl"),
            A("PHOSPHORUS","P","H2O"),
            A("POTASSIUM","K","HCl"), A("POTASSIUM","K","HNO3"),
            A("SILVER","Ag","HNO3"),
            A("SODIUM","Na","HCl"), A("SODIUM","Na","HNO3"),
            A("TELLURIUM","Te","HCl"),
            A("TIN","Sn","HCl"),
            A("VANADIUM","V","H2SO4"), A("VANADIUM","V","HNO3"),
            A("ZINC","Zn","HCl"), A("ZINC","Zn","HNO3"),
        };

        private static ProductItem S(string name, string cas, string pack, string mw = "", string hs = "", string formula = "", string un = "-", string imco = "-") =>
            new ProductItem { Name = name, CasNo = cas, Packaging = pack, MolWeight = mw, HsCode = hs, Formula = formula, UnNo = un, Imco = imco };

        private static List<ProductItem> StainItems() => new()
        {
            S("ACRIDINE ORANGE For Microscopical Staining","10127-02-03","-"),
            S("ACRIDINE YELLOW G","135-49-9","25 gm","273.76","32129090","C15H16ClN3"),
            S("ACRIFLAVINE For Biochemistry","8063-24-9","-","","","","3077","9"),
            S("ALCIAN BLUE 8GX For Microscopy","33864-99-2","5 gm, 10 gm, 25 gm","","32041979"),
            S("ALIZARINE CYANINE GREEN 75% dye content","4403-90-1","25 gm, 100 gm","622.59","29147990","C28H20N2Na2O8S2"),
            S("ALLURA RED 80%","25956-17-6","100 gm, 500 gm","496.42","32050000","C18H14N2Na2O8S2"),
            S("AMARANTH Extra Pure","915-67-3","25 gm, 100 gm, 500 gm","604.48","32041984","C20H11N2Na3O10S3"),
            S("ANILINE BLUE (SPIRIT SOLUBLE) For Microscopy","8004-91-9","25 gm, 100 gm, 500 gm","737.73","32041251","C32H25N3Na2O9S3"),
            S("ANILINE BLUE (WATER SOLUBLE) For Microscopy","28983-56-4","25 gm, 100 gm, 500 gm","799.80","32041251","C37H27N3Na2O9S3"),
            S("AURAMINE For Microscopy","2465-27-2","25 gm, 100 gm","303.84","32041321","C17H22N3Cl","2811","6.1"),
            S("AZOCARMINE G For Histology","25641-18-3","5 gm, 25 gm","579.59","32049000","C28H18N3NaO6S2"),
            S("AZUR A For Microscopy","531-53-3","5 gm, 25 gm","291.80","32049000","C14H14ClN3S"),
            S("AZUR B 80% dye content For Microscopy","531-55-5","5 gm, 25 gm","305.83","32049000","C15H16ClN3S"),
            S("AZUR II For Microscopy","37247-10-2","10 gm, 25 gm, 100 gm","625.68","32049000","C16H18N3S·C15H16N3S·2Cl"),
            S("AZUR II EOSINE For Microscopy","53092-85-6","25 gm","","32129090"),
            S("BIEBRICH SCARLET 70% dye content For Microscopy","4196-99-0","25 gm, 100 gm","556.49","32049000","C22H14N4Na2O7S2"),
            S("BISMARCK BROWN (R) For Microscopy","5421-66-9","25 gm, 100 gm, 500 gm","461.39","32041392","C21H24N8·2HCl"),
            S("BISMARCK BROWN Y (G) For Microscopy","10114-58-6","25 gm, 100 gm, 1 kg","419.32","32129020","C18H18N8·2HCl"),
            S("BLUE TETRAZOLIUM 95% AR","1871-22-3","1 gm, 5 gm","727.66","32129090","C40H32N8O2Cl2"),
            S("BORAX CARMINE GRENACHER For Microscopy","NA","25 gm","","32030090"),
            S("BRILLIANT CRESYL BLUE For Microscopy","81029-05-02","5 gm, 25 gm","385.96","32049000","C17H20N3OCl·½ZnCl2"),
            S("BRILLIANT GREEN INDICATOR 95% dye content","0633-03-04","25 gm, 100 gm, 500 gm","482.65","32041310","C27H34N2O4S"),
            S("CARBOL FUCHSIN POWDER For Microscopy","4197-24-4","25 gm, 100 gm, 500 gm","","32041990","","2923","8, 6.1"),
            S("CARBOL XYLENE For Microscopy","NA","500 ml","","32129090","","1307","3"),
            S("CARMINE For Microscopy","1390-65-4","5 gm, 25 gm, 100 gm","","32030090"),
            S("CARMINIC ACID 98% For Microscopy","1260-17-9","1 gm, 5 gm","492.40","32030090","C22H20O13"),
            S("CARMOISINE A 50% dye content Extra Pure","3567-69-9","25 gm, 100 gm","502.43","32041219","C20H12N2Na2O7S2"),
            S("CELESTIN BLUE For Microscopy","1562-90-9","5 gm, 25 gm","363.80","32049000","C17H18ClN3O4"),
            S("CHLOROPHENOL RED INDICATOR AR","4430-20-0","5 gm, 25 gm, 100 gm","423.27","29349900","C19H12Cl2O5S"),
            S("CHROME AZUROL S","1667-99-8","10 gm, 25 gm","605.29","32049000","C23H13Cl2Na3O9S"),
            S("CHROMOTROPE 2B","548-80-1","5 gm, 25 gm","513.37","29270090","C16H9N3Na2O10S2"),
            S("CHROMOTROPE 2R 85% For Microscopical Staining","4197-07-03","25 gm","468.37","32129090","C16H10N2Na2O8S2"),
            S("CHRYSOIDINE R For Microscopy","4438-16-8","25 gm, 100 gm","262.74","32049000","C13H15N4Cl"),
            S("CHRYSOIDINE Y For Microscopy","532-82-1","25 gm, 100 gm","248.71","32129090","C12H12N4·HCl"),
            S("COOMASIE BRILLIANT BLUE G","6104-58-1","5 gm, 25 gm, 100 gm","854.02","32041259","C47H48N3NaO7S2"),
            S("COOMASIE BRILLIANT BLUE R","6104-59-2","5 gm, 25 gm, 100 gm","825.97","32041259","C45H44N3NaO7S2"),
            S("COPPER PHTHALOCYANINE, DYE CONTENT 95%","147-14-8","-"),
            S("COUMARIN 6 98% Laser Grade","38215-36-0","250 gm","146.15","29322010","C9H6O2"),
            S("CRESYL VIOLET (ACETATE) 70% dye content For Microscopy","10510-54-0","1 gm, 5 gm","321.33","32049000","C18H15N3O3"),
            S("CRYSTAL VIOLET 88% dye content For Microscopy","548-62-9","25 gm, 100 gm, 500 gm","407.98","32049000","C25H30N3Cl","3077","9"),
            S("CRYSTAL VIOLET 96% AR","548-62-9","25 gm, 100 gm, 500 gm","407.98","32049000","C25H30N3Cl","3077","9"),
            S("EOSIN BLUE 85% dye content For Microscopy","548-24-3","25 gm, 100 gm, 500 gm","624.06","32041293","C20H6Br2N2O9Na2"),
            S("EOSIN SPIRIT SOLUBLE For Microscopical Staining","6359-05-03","25 gm, 100 gm, 500 gm","714.03","32049000","C22H11Br4KO5"),
            S("EOSIN YELLOW 90% dye content For Microscopy","17372-87-1","25 gm, 100 gm, 500 gm","691.85","32041299","C20H6Br4Na2O5"),
            S("ERIOGLAUCINE Indicator grade","3844-45-9","5 gm, 25 gm, 100 gm","792.85","32129090","C37H34Na2N2O9S3"),
            S("ERYTHROSINE B 80% For Microscopy","16423-68-0","25 gm, 100 gm","879.84","32049000","C20H6I4Na2O5"),
            S("ETHYL RED","76058-33-8","25 gm, 100 gm","297.36","29270090","C17H19N3O2"),
            S("ETHYL VIOLET For Microscopy","2390-59-2","25 gm, 100 gm","492.14","32041341","C31H42N3Cl"),
            S("EVANS BLUE 85% For Microscopy","314-13-6","5 gm, 25 gm, 100 gm","960.81","32049000","C34H24N6Na4O14S4"),
            S("FAST GARNET GBC SALT 75% dye content Extra Pure","101-89-3","5 gm, 25 gm","334.35","32049000","C14H14N4O4S"),
            S("FAST GREEN FCF For Microscopy","2353-45-9","5 gm, 25 gm, 100 gm","808.85","32041900","C37H34N2O10S3Na2"),
            S("FIELD STAIN A For Microscopy","NA","5 gm, 25 gm, 100 gm","","32041929"),
            S("FIELD STAIN B For Microscopy","NA","5 gm, 25 gm, 100 gm","","32041929"),
            S("FLUORESCEIN 95%","2321-07-05","5 gm, 100 gm, 500 gm","332.31","32049000","C20H12O5"),
            S("FUCHSIN ACID For Microscopy","3244-88-0","25 gm, 100 gm, 500 gm","585.54","32041216","C20H17N3Na2O9S3"),
            S("FUCHSIN BASIC 85% dye content For Microscopy","632-99-5","25 gm, 100 gm, 500 gm","337.85","32041399","C20H20ClN3"),
            S("GIEMSA'S STAIN For Microscopy","51811-82-6","25 gm, 100 gm, 500 gm","291.80","32049000","C14H14ClN3S"),
            S("GRAM’S IODINE For Microscopical Staining","NA","25 gm, 100 gm","","38220090"),
            S("HEMATOXYLIN STAIN 80% For Microscopical Staining","517-28-2","5 gm, 25 gm, 100 gm","302.28","32030090","C16H14O6·xH2O"),
            S("INDIAN INK","NA","100 ml, 500 ml","","38220090"),
            S("JANUS GREEN B 65% For Microscopy","2869-83-2","5 gm, 10 gm, 25 gm","511.06","32041399","C30H31ClN6"),
            S("JENNER'S STAIN For Microscopy","62851-42-7","25 gm","","32041399"),
            S("LEISHMAN’S STAIN For Microscopy","12627-53-1","25 gm, 100 gm, 500 gm","","32041959"),
            S("LIGHT GREEN 65% For Microscopy","5141-20-8","25 gm, 100 gm, 500 gm","792.85","32041229","C37H34N2Na2O9S3"),
            S("LISSAMINE GREEN Indicator grade","3087-16-9","25 gm, 100 gm","576.62","32049000","C27H25N2NaO7S2"),
            S("M.T.T. TETRAZOLIUM AR","298-93-1","100 mg, 250 mg, 1 gm","414.32","29339900","C18H16BrN5S"),
            S("MALACHITE GREEN For Microscopy","2437-29-8","25 gm, 100 gm, 500 gm","927.02","32041361","C52H54N4O12","2811","6.1"),
            S("MARTIUS YELLOW For Microscopy","605-69-6","25 gm, 100 gm","234.17","32049000","C10H6N2O5"),
            S("MAY AND GRUNWALD’S STAIN For Microscopy","NA","25 gm, 100 gm, 500 gm","","32049000"),
            S("MELDOLA'S BLUE","7057-57-0","-"),
            S("METHYL BLUE For Microscopy","28983-56-4","25 gm, 100 gm, 500 gm","799.80","32041251","C37H27N3O9S3Na2"),
            S("METHYL GREEN 65% dye content For Microscopical Staining","7114-03-06","5 gm, 25 gm, 100 gm","608.78","32049000","C27H35BrClN3·ZnCl2"),
            S("METHYL VIOLET For Microscopy","8004-87-3","25 gm, 100 gm, 500 gm","393.96","32041341","C24H27N3·HCl","3077","9"),
            S("METHYLENE BLUE 82% For Microscopy","61-73-4","125 ml, 500 ml","","32041351","C16H18ClN3S·xH2O"),
            S("METHYLENE BLUE 95% AR","61-73-4","25 gm, 100 gm, 500 gm","319.85","32041351","C16H18ClN3S·xH2O"),
            S("METHYLENE BLUE POLYCHROME For Microscopy","NA","25 gm","","32041351"),
            S("NAPHTHOL GREEN B For Microscopy","19381-50-1","25 gm, 100 gm, 500 gm","878.46","32049000","C30H15FeN3Na3O15S3"),
            S("NEOTETRAZOLIUM CHLORIDE AR","298-95-3","1 gm, 5 gm","667.60","29339900","C38H28N8Cl2"),
            S("NEW FUCHSIN 75% For Microscopy","3248-91-7","25 gm, 100 gm","365.91","32049000","C22H24ClN"),
            S("NEW METHYLENE BLUE ZINC CHLORIDE SALT 90% dye content","6586-05-06","5 gm, 25 gm, 100 gm","416.05","32041351","C18H22ClN3S·½ZnCl2"),
            S("NICKEL PHTHALOCYANINE 95%","14055-02-08","-"),
            S("NIGROSINE ALCOHOL SOLUBLE For Microscopy","11099-03-09","25 gm, 100 gm, 500 gm","","32041990"),
            S("NIGROSINE WATER SOLUBLE For Microscopy","8005-03-06","25 gm, 100 gm, 500 gm","","32041231"),
            S("NILE BLUE CHLORIDE For Microscopy","2381-85-3","25 gm, 100 gm","353.85","32041359","C20H20ClN3O"),
            S("NILE BLUE SULPHATE 90% dye content For Microscopy","3625-57-8","10 gm, 25 gm","732.85","32049000","C40H40N6O6S"),
            S("NITRAZINE YELLOW Indicator grade","5423-07-04","5 gm, 25 gm","542.36","32041329","C16H8N4Na2O11S2"),
            S("NITRO B.T. 98% AR","298-83-9","100 mg, 500 mg, 1 gm","817.65","32041990","C40H30N10O6Cl2"),
            S("NUCLEAR FAST RED","6409-77-4","-"),
            S("OIL RED O For Electrophoresis","1320-06-05","10 gm, 25 gm","408.49","32049000","C26H24N4O"),
            S("ORANGE G INDICATOR 80% dye content For Microscopy","1936-15-8","25 gm, 100 gm, 500 gm","452.37","32049000","C16H10N2Na2O7S2"),
            S("ORCEIN For Microscopy","1400-62-0","5 gm, 10 gm","","32030090"),
            S("ORCINOL MONOHYDRATE 99% For Synthesis","6153-39-5","10 gm, 25 gm, 100 gm","142.16","29071190","C7H8O2·H2O"),
            S("PARAROSANILINE BASE 95% dye content For Microscopy","467-62-9","25 gm, 100 gm","305.37","32041929","C19H19N3O"),
            S("PARAROSANILINE CHLORIDE 88% dye content Extra Pure","569-61-9","25 gm, 100 gm","323.82","32041299","C19H18ClN3"),
            S("PATENT BLUE V (VF) For Microscopy","129-17-9","25 gm, 100 gm","566.66","32049000","C27H31N2NaO6S2"),
            S("PHLOXIN B For Microscopy","18472-87-2","25 gm, 100 gm","829.63","32049000","C20H2Br4Cl4Na2O5"),
            S("PONCEAU S For Electrophoresis","6226-79-5","25 gm, 100 gm","760.56","32049000","C22H12N4Na4O13S4"),
            S("PROFLAVINE HEMISULPHATE DIHYDRATE Extra Pure","1811-28-5","10 gm, 25 gm","552.62","29335990","C13H11N·0.5H2SO4·xH2O"),
            S("PYRANINE 77% dye content","6358-69-6","-"),
            S("PYROCATECHOL VIOLET AR","115-41-3","1 gm, 5 gm","386.38","32049000","C19H14O7S"),
            S("PYROGALLOL RED AR","32638-88-3","1 gm","400.36","29349900","C19H12O8S"),
            S("PYRONIN B","2150-48-3","5 gm","1042.22","32049000","C42H54Cl8Fe2N4O2"),
            S("PYRONIN G 50% dye content For Microscopy","92-32-0","5 gm","302.80","32049000","C17H19ClN2O"),
            S("QUINOLINE YELLOW For Microscopy","8004-92-0","25 gm","477.38","29333990","C19H9NNa2O8S2"),
            S("RHODAMINE B For Microscopy","81-88-9","25 gm, 100 gm, 500 gm","479.01","32041342","C28H31ClN2O3"),
            S("ROSE BENGAL 85% dye content AR","632-69-9","25 gm, 100 gm","1017.64","32041299","C20H2Cl4I4Na2O5"),
            S("RUTHENIUM RED 99% For Microscopy","11103-72-3","1 gm, 10 gm","858.42","28439019","Cl6H42N14O2Ru3"),
            S("SAFRANINE For Microscopy","477-73-6","25 gm, 100 gm, 500 gm","350.84","32041310","C20H19ClN4"),
            S("SOLVENT BLUE 38","1328-51-4","-"),
            S("SUDAN BLACK B 60% dye content For Microscopy","4197-25-5","25 gm, 100 gm","456.54","32049000","C29H24N6"),
            S("SUDAN I","0842-07-09","10 gm, 25 gm, 100 gm","248.28","32049000","C16H12N2O"),
            S("SUDAN III 85% dye content For Microscopy","85-86-9","25 gm, 100 gm, 500 gm","352.39","32049000","C22H16N4O"),
            S("SUDAN IV For Microscopy","85-83-6","25 gm, 100 gm, 500 gm","380.44","32049000","C24H20N4O"),
            S("TARTRAZINE AR / For Microscopy","1934-21-0","25 gm, 100 gm, 500 gm","534.4","32041982","C16H9N4O9S2Na3"),
            S("TETRAZOLIUM SALT 99% AR","298-96-4","10 gm, 25 gm, 100 gm","334.80","29339900","C19H15ClN4"),
            S("TETRAZOLIUM VIOLET AR","1719-71-7","1 gm","384.87","32049000","C23H17N4Cl"),
            S("THIOFLAVINE T Extra Pure","2390-54-7","5 gm, 25 gm","318.87","32041329","C17H19ClN2S"),
            S("TOLUIDINE BLUE O 80% dye content For Microscopy","92-31-9","25 gm, 100 gm, 500 gm","305.83","32049000","C15H16ClN3S"),
            S("TROPAEOLIN OO For Microscopy","554-73-4","25 gm, 100 gm","375.38","32129090","C18H14N3NaO3S"),
            S("TRYPAN BLUE 70% dye content For Microscopy","72-57-1","25 gm, 100 gm","960.81","32049000","C34H24N6O14S4Na4"),
            S("VICTORIA BLUE For Microscopy","2580-56-5","25 gm, 100 gm, 500 gm","506.10","32041352","C33H32ClN3"),
            S("WRIGHT'S STAIN For microscopical staining","68988-92-1","25 gm, 100 gm, 500 gm","","32049000"),
            S("XYLENE CYANOL FF EXTRA PURE","2650-17-1","5 gm, 25 gm","538.61","32041979","C25H27N2NaO6S2"),
            S("XYLIDINE PONCEAU For Microscopy","3761-53-3","25 gm, 100 gm, 500 gm","480.43","32049000","C18H14N2Na2O7S2"),
        };
    }
}
