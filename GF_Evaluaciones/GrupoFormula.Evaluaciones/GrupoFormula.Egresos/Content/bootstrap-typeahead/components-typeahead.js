var ComponentsTypeahead = function () {

    var handleTwitterTypeahead = function() {

        // PARA PRODUCTOS
        // instantiate the bloodhound suggestion engine
        var numbers = new Bloodhound({
            datumTokenizer: function (d) { return Bloodhound.tokenizers.whitespace(d.num); },
            queryTokenizer: Bloodhound.tokenizers.whitespace,
            identify: function (d) {
                console.log(d.num);
                return { id: d.id };
            },
          local: [

              { id: '432', num: 'BOLETOS DE AVION' },
              { id: '433', num: 'ESTACIONAMIENTOS' },
              { id: '434', num: 'UNIFORMES' },
              { id: '435', num: 'TELEFONOS MOVILES' },
              { id: '436', num: 'EXTINTORES' },
              { id: '437', num: 'MEDICAMENTOS' },
              { id: '438', num: 'IMPRESOS' },
              { id: '439', num: 'BROCHE P/ARCHIVO ACCO 8CM.C/50 PZA' },
              { id: '439', num: 'CLIP STANDARD NO.1 C/100 PZAS P1650' },
              { id: '439', num: 'CLIP STANDARD NO.2 C/100 PZAS. P1660' },
              { id: '439', num: 'CLIP GOTICO NO.1 C/100 PZAS. P1680' },
              { id: '439', num: 'CLIP GOTICO NO.2 C/100 PZAS. P1690' },
              { id: '439', num: 'CLIP MARIPOSA NO.1 C/12 PZAS. P1710' },
              { id: '439', num: 'CLIP MARIPOSA NO. 2 C/50 PZAS. P1720' },
              { id: '439', num: 'GRAPA HEAVY DUTY SF13 15/16" 160/210HJS' },
              { id: '439', num: 'CHINCHETA PINS PUHS COLORES C/100 P1167' },
              { id: '439', num: 'CHINCHES ANTIOXIDANTES ACERO NIQ. NO. 2' },
              { id: '439', num: 'SEPARADOR MULTIDEX A-Z P0448' },
              { id: '439', num: 'SEPARADOR MULTIDEX MENSUAL P0449' },
              { id: '439', num: 'SEPARADOR BASICO WILSON JONES 5 DIV.' },
              { id: '439', num: 'SEPARADOR BASICO WILSON JONES 8 DIV.' },
              { id: '439', num: 'SEPARADOR BASICO WILSON JONES 15 DIV.' },
              { id: '439', num: 'SEPARADOR BASICO WILSON JONES MENSUAL' },
              { id: '439', num: 'SUJETADOC. ACCO CHICO 3/4" 19MM C/12 PZA' },
              { id: '439', num: 'SUJETADOC. ACCO MED.1 1/4" 32MM C/12 PZA' },
              { id: '439', num: 'SUJETADOC. ACCO GRANDE 2" 50MM C/12 PZA' },
              { id: '439', num: 'REPUESTO NAVAJA P/CUTTER CHICO C/10' },
              { id: '439', num: 'SACAPUNTAS DE PLASTICO ESCOLAR' },
              { id: '439', num: 'PIZARRON CORCHO 40X60' },
              { id: '439', num: 'MARCATEXTOS HI-LITER AVERY AMARILLO' },
              { id: '439', num: 'MARCATEXTOS HI-LITER AVERY ROSA' },
              { id: '439', num: 'MARCATEXTOS HI-LITER AVERY AZUL' },
              { id: '439', num: 'MARCATEXTOS HI-LITER AVERY VERDE' },
              { id: '439', num: 'MARCATEXTOS HI-LITER AVERY NARANJA' },
              { id: '439', num: 'BASE P/CALENDARIO' },
              { id: '439', num: 'CHAROLA 3 NIVELES T/CARTA HUMO' },
              { id: '439', num: 'COJIN DE CERA "CUENTAFACIL" CHICO 14 GRS' },
              { id: '439', num: 'CUTTER METALICO BLISTER C/1 PZA' },
              { id: '439', num: 'CUTTER CHICO C/ALMA DE METAL' },
              { id: '439', num: 'PORTAMINAS AZOR XRAY 0.5 MM CVE. 6460' },
              { id: '439', num: 'MARCATEXTOS VISION PLUS AMARILLO' },
              { id: '439', num: 'MARCATEXTOS VISION PLUS NARANJA' },
              { id: '439', num: 'MARCATEXTOS VISION PLUS ROSA' },
              { id: '439', num: 'MARCATEXTO VISION PLUS C/5 COL.' },
              { id: '439', num: 'MARCADOR MAGISTRAL DIDACTICO AZUL' },
              { id: '439', num: 'MARCADOR MAGISTRAL DIDACTICO NEGRO' },
              { id: '439', num: 'MICA P/4 CD C/10 MICAS MOD.374' },
              { id: '439', num: 'PERFORADORA PEGASO 800 FUNDIDA' },
              { id: '439', num: 'MICA PROTECTORA T/C KINERA 360 C/100' },
              { id: '439', num: 'PUNTILLAS AZOR 0.5 MM. C/12 MINAS 6405' },
              { id: '439', num: 'REGISTRADOR LEFORT T/CARTA' },
              { id: '439', num: 'REVISTERO AZOR NEGRO' },
              { id: '439', num: 'TINTA P/SELLO ROLAPLICA P/SELLO AZUL' },
              { id: '439', num: 'TINTA P/SELLO ROLAPLICA P/SELLO NEGRA' },
              { id: '439', num: 'CORRECTOR LIQUID PAPER 20 ML' },
              { id: '439', num: 'CORRECTOR PAPER MATE CINTA DRYLINE GRIP' },
              { id: '439', num: 'GOMA PAPER MATE T/LAPIZ ERACER 1011010' },
              { id: '439', num: 'LAPIZ MIRADO GRAFITO NO.2 MEDIANO' },
              { id: '439', num: 'MARCADOR ESTERBROOK NEGRO' },
              { id: '439', num: 'MARCADOR SHARPIE PERMAN. P/FINO NGO.' },
              { id: '439', num: 'BOLIGRAFO BIC P/FINO F-290 AZUL' },
              { id: '439', num: 'BOLIGRAFO BIC P/FINO F-290 NEGRO' },
              { id: '439', num: 'BOLIGRAFO BIC P/FINO F-290 ROJO' },
              { id: '439', num: 'BOLIGRAFO BIC P/MED. M-250 AZUL' },
              { id: '439', num: 'BOLIGRAFO BIC P/MED. M-250 NEGRO' },
              { id: '439', num: 'BOLIGRAFO BIC P/MED. M-250 ROJO' },
              { id: '439', num: 'BOLIGRAFO BIC- SHIMERS ROSA' },
              { id: '439', num: 'CORRECTOR BIC T/PLUMA SHAKE S' },
              { id: '439', num: 'LAPIZ ADHESIVO BIC 36 GRS.' },
              { id: '439', num: 'ENGRAPADORA BOSTITCH B310 USO RUDO' },
              { id: '439', num: 'ENGRAPADORA BOSTITCH B440 LARGA' },
              { id: '439', num: 'GRAPA BOSTITCH 5/8 HEAVY DUTTY C/1000' },
              { id: '439', num: 'CALCULADORA CASIO BASICA 12 DIG. MX120' },
              { id: '439', num: 'CARTULINA OPALINA T/C 225GR FACIA C/100' },
              { id: '439', num: 'PAPEL BOND T/CARTA AMARI. NEON C/100 HJS' },
              { id: '439', num: 'PAPEL OPALINA T/C 120GRS. FACIA C/100HJ' },
              { id: '439', num: 'PILA ALCALINA DURACELL 9V C/1' },
              { id: '439', num: 'PILA ALCALINA DURACELL AA C/4' },
              { id: '439', num: 'PILA ALCALINA DURACELL AAA C/4' },
              { id: '439', num: 'CARPETA BLANCA T/C 1/2" H-RED PANORAMA' },
              { id: '439', num: 'CARPETA BLANCA T/C 1" H-RED PANORAMA' },
              { id: '439', num: 'CARPETA BLANCA T/C 1 1/2" H-RED PANORAMA' },
              { id: '439', num: 'CARPETA BLANCA T/C 2" H-RED PANORAMA' },
              { id: '439', num: 'CARPETA NEGRA T/C 2" H-D PANORAMA' },
              { id: '439', num: 'CARPETA BLANCA T/C 3" H-D PANORAMA' },
              { id: '439', num: 'CARPETA BLANCA T/C 4" H-D PANORAMA' },
              { id: '439', num: 'FOLDER PENDAFLEX T/C AZUL INTENSO C/50PZ' },
              { id: '439', num: 'FOLDER PENDAFLEX T/C COLS.INTENSO C/50PZ' },
              { id: '439', num: 'FOLDER PENDAFLEX T/O AZUL INTENSO C/50PZ' },
              { id: '439', num: 'FOLDER COLG.PENDAFLEX T/C VDE TRAD. C/25' },
              { id: '439', num: 'FOLDER OXFORD T/CARTA C/100 PZS. AZUL' },
              { id: '439', num: 'FOLDER OXFORD T/CARTA C/100 PZS. CREMA' },
              { id: '439', num: 'FOLDER OXFORD T/CARTA C/100 PZS. VERDE' },
              { id: '439', num: 'MICA PROTECTORA T/C ANTIREF. C/100 64000' },
              { id: '439', num: 'SEPARADOR OMNIDEX 10 POSICIONES' },
              { id: '439', num: 'SEPARADOR OMNIDEX 12 POSICIONES' },
              { id: '439', num: 'BLOCK ESTRELLA TAQUIGRAFIA LARGA 80 HJS.' },
              { id: '439', num: 'GOMA DE MIGAJON FACTIS S-20' },
              { id: '439', num: 'PAPEL STOCK 9 1/2 X 11 1TTO. BCO FORMATO' },
              { id: '439', num: 'CAJA P/ARCH.MUERTO T/O 49.5X36X25.5' },
              { id: '439', num: 'CAJA P/ARCH.MUERTO T/O LARGA 61X36X25' },
              { id: '439', num: 'SOBRE MANILA ENG T/ESQ 17X25 90GRS C/50' },
              { id: '439', num: 'SOBRE BLANCO ENG T/CTA 23X30.5 90GR.C/50' },
              { id: '439', num: 'SOBRE MANILA ENG T/CTA 23X30.5 C/50' },
              { id: '439', num: 'SOBRE MANILA C/HILO T/CTA 23X30.5 C/25' },
              { id: '439', num: 'SOBRE MANILA ENG T/OF 24X34 90GRS. C/50' },
              { id: '439', num: 'SOBRE MANILA ENG EXTOF 25.5X34 90GR C/50' },
              { id: '439', num: 'SOBRE P/CDÔS 12.5X12.5 90GRS. C/100 BCO' },
              { id: '439', num: 'SOBRE COIN NO.5 90 GRS. C/100 S05-MG' },
              { id: '439', num: 'PASTA GBPLAK T/C RAYADA CRISTAL C/25JGS.' },
              { id: '439', num: 'PASTA GBPLAK T/C SOLIDO NEGRO C/25 JGOS' },
              { id: '439', num: 'LAPIZ ADHESIVO PRITT 42 GRS' },
              { id: '439', num: 'LAPIZ ADHESIVO PRITT 22 GRS' },
              { id: '439', num: 'DEDAL DE HULE NO. 11.5' },
              { id: '439', num: 'DEDAL DE HULE NO. 12' },
              { id: '439', num: 'LIGA DE HULE NATURAL CAJA NO. 18 C/100G' },
              { id: '439', num: 'LIGA DE HULE NATURAL BOLSA NO. 18 80GR.' },
              { id: '439', num: 'CINTA ADHESIVA JANEL 119 18 X 33' },
              { id: '439', num: 'CINTA ADHESIVA JANEL 119 18 X 65' },
              { id: '439', num: 'CINTA ADHESIVA JANEL 119 24 X 65' },
              { id: '439', num: 'CINTA TRANSPARENTE JANEL 155 48 X 150' },
              { id: '439', num: 'CINTA CANELA JANEL 156 48 X 150' },
              { id: '439', num: 'NOTAS MEMOTIP CUBO NEON 3X3" 7.62X7.62' },
              { id: '439', num: 'DESPACHADOR JANEL P/DIUREX GRANDE' },
              { id: '439', num: 'NOTAS MEMOTIP JANEL MINICUBO 2X2" PASTEL' },
              { id: '439', num: 'NOTAS MEMOTIP JANEL 3 X 3 600HJS. COLORE' },
              { id: '439', num: 'NOTAS MEMOTIP JANEL 53 1.5 X 2" C/12 PZ' },
              { id: '439', num: 'NOTAS MEMOTIP JANEL 54 3 X 3" 7.5X7.5' },
              { id: '439', num: 'NOTAS MEMOTIP JANEL 56 2 X 3" 5.4X7.56' },
              { id: '439', num: 'NOTAS MEMOTIP JANEL 57 3 X 4" 7.56X10.08' },
              { id: '439', num: 'PAPEL BOND KIMBERLY DUPLICADOR T/O C/500' },
              { id: '439', num: 'PAPEL BOND KIMBER ECOL. SCRIBE T/C C/500' },
              { id: '439', num: 'PAPEL BOND ECOLOGICO T/O C/500' },
              { id: '439', num: 'CORRECTOR KORES LIQUIDO BASE AGUA 20ML' },
              { id: '439', num: 'REFUERZO LESA P/HOJAS C/100 PZAS BLANCO' },
              { id: '439', num: 'ROLLO PAPEL BOND P/SUMADORA 57 MM' },
              { id: '439', num: 'SACAPUNTAS MAPED DE PLASTICO' },
              { id: '439', num: 'CLASIFICADOR TRIPLE VERT.MESH NEGRO' },
              { id: '439', num: 'CINTA ADHESIVA 3M 550 12X30 C/DESPACHAD.' },
              { id: '439', num: 'CINTA MAGICA 3M 810 12 X 33' },
              { id: '439', num: 'CINTA MAGICA 3M 810 18X33' },
              { id: '439', num: 'CINTA MAGICA 3M 810 19 X5 C/DESP.' },
              { id: '439', num: 'BANDERITAS PAPEL ULTRA 200HJS.' },
              { id: '439', num: 'MINIBANDERITA POST-IT 3M 683-4AB C/4 COL' },
              { id: '439', num: 'DESPACHADOR 3M C-38 33 MTS.' },
              { id: '439', num: 'NOTAS POSTÌT 3M POP UP C/5 COL.NEON' },
              { id: '439', num: 'NOTAS POST-IT 3M POP UP C/6 COL.ULTRA' },
              { id: '439', num: 'TIJERA 3M 1426 MULTIUSOS 6"' },
              { id: '439', num: '2053 COMPROBANTE DE GASTOS 1/4 CTA' },
              { id: '439', num: 'FOLDER FLASHFILE T/C ROJO C/100 PZAS.' },
              { id: '439', num: 'FOLDER FLASHFILE T/C AMARILLO C/25 PZAS' },
              { id: '439', num: 'FOLDER ECONOFILE T/CARTA AZUL C/100 PZA' },
              { id: '439', num: 'FOLDER FLASHFILE T/C ROJO C/25 PZAS' },
              { id: '439', num: 'FOLDER FLASHFILE T/C ARCOIRIS C/100 PZAS' },
              { id: '439', num: 'FOLDER C/COSTILLA T/C TRANSPARENTE C/10' }


          ]
        });

        // initialize the bloodhound suggestion engine
        numbers.initialize();
         
        // PRODUCTO
        if (App.isRTL()) {
          $('#typeahead_example_1').attr("dir", "rtl");  
        }
        $('#typeahead_example_1').typeahead(null, {
            displayKey: 'num',
          hint: (App.isRTL() ? false : true),
          source: numbers.ttAdapter()
        });

        


        // PARA PROVEEDORES
        
        var proveedores = new Bloodhound({
            datumTokenizer: function (d) { return Bloodhound.tokenizers.whitespace(d.num); },
            queryTokenizer: Bloodhound.tokenizers.whitespace,
            //identify: function (d) {
            //    return { id: d.id };
            //},
            local: [

                { id: '1', num: 'ACDI ARQUITECTOS SA DE CV' },
                { id: '2', num: 'ACM SERVICIOS INTEGRALES DE MERCADOTECNIA Y PUBLICIDAD EN MEXICO' },
                { id: '3', num: 'ACOSTA ALCALA ANGELA AIDA' },
                { id: '4', num: 'ACOSTA PI—ON JESUS JAEL' },
                { id: '5', num: 'ADD MARKETING SA DE CV' },
                { id: '6', num: 'AGENCIA DE PUBLICIDAD Y MERCADEO SA' },
                { id: '7', num: 'AGUILETA FLORES MARCO ANTONIO' },
                { id: '8', num: 'ALCANTARA VAZQUEZ LUIS' },
                { id: '9', num: 'ALDEA SOLUTIONS INC' },
                { id: '10', num: 'ALESTRA S DE RL DE CV' },
                { id: '11', num: 'ALONSO ABOGADOS S C' },
                { id: '12', num: 'ALVARADO BUENO ANA MARIA' },
                { id: '13', num: 'ALVARADO GUERRA KARLA ARGENTINA' },
                { id: '14', num: 'ALVAREZ RUIZ MARCELA' },
                { id: '15', num: 'AMERICAN EXPRESS (LUIS MEZA)' },
                { id: '16', num: 'ARJONA OCHOA HERNAN' },
                { id: '17', num: 'AT&T COMERCIALIZACION MOVIL S DE RL DE CV' },
                { id: '18', num: 'AUDIO RADIOFRECUENCIA E INGENIERIA (USD)' },
                { id: '19', num: 'BARRADAS RODRIGUEZ ENRIQUE' },
                { id: '20', num: 'BORPES MEDIA SOLUTIONS SA DE CV' },
                { id: '21', num: 'BUSTAMANTE CELAYETA ALBERTO' },
                { id: '22', num: 'CABLEVISION SA DE CV' },
                { id: '23', num: 'CALDERON DE LA BARCA ROMERO MARIA ELENA' },
                { id: '24', num: 'CALDERON GUEL ERICK' },
                { id: '25', num: 'CAMPOS SUAREZ JOSE ENRIQUE' },
                { id: '26', num: 'CASTILLO VELAZQUEZ JOSE LUIS' },
                { id: '27', num: 'CHAMORRO DE LA ROSA JOSE LUIS' },
                { id: '28', num: 'CLUB CAMPESTRE DE LA CIUDAD DE MEXICO SA DE CV' },
                { id: '29', num: 'COMERCIALIZADORA Y PUBLICIDAD ROBEN SA DE CV' },
                { id: '30', num: 'COMUNICACIONES LARSA SA DE CV' },
                { id: '31', num: 'CONSORCIO GASOLINERO PLUS S A DE C V' },
                { id: '32', num: 'CONSTRUCTORA SELLO SA DE CV' },
                { id: '33', num: 'CORPORACION NOVAVISION S DE R L DE C V' },
                { id: '34', num: 'CUERPO DE VIGILANCIA AUXILIAR Y URBANA DEL EDO DE MEXICO' },
                { id: '35', num: 'DESENTIS VALDEZ JORGE' },
                { id: '36', num: 'DIAZ MARTINEZ MARIO ALBERTO' },
                { id: '37', num: 'DIGITAL SIGNAGE SOLUTIONS SA (USD)' },
                { id: '38', num: 'DISE—OS Y PUBLICACIONES MOON SA DE CV' },
                { id: '39', num: 'DISTRIBUIDORA E IMPORTADORA DE RADIODIFUSION SA DE CV' },
                { id: '40', num: 'EDICIONES DEL NORTE S A DE C V' },
                { id: '41', num: 'ENVIPAQ LOGISTICS SA DE CV' },
                { id: '42', num: 'ESPINOSA NAVARRETE MARIA ELENA' },
                { id: '43', num: 'FERRAL DE LA FUENTE Y ASOCIADOS S C' },
                { id: '44', num: 'FIGAREDO CANTU GERMAN' },
                { id: '45', num: 'FIGUEROA CAMPOS PABLO CESAR' },
                { id: '46', num: 'FLORECIMIENTO HUMANO AC' },
                { id: '47', num: 'FONSECA LOPEZ JESUS RENATO' },
                { id: '48', num: 'FORMULA EJECUTIVA S DE RL DE CV' },
                { id: '49', num: 'GONZALEZ ACEVEDO EMILIO RAUL' },
                { id: '50', num: 'GRUPO METALCO SA DE CV' },
                { id: '51', num: 'GUERRERO ROJAS JULIO CESAR' },
                { id: '52', num: 'GUZMAN ESPINOZA ZORAYA BETSABE' },
                { id: '53', num: 'HOTELES MARIA EUGENIA SA DE CV' },
                { id: '54', num: 'IBARRA REINA GEORGINA ADRIANA' },
                { id: '55', num: 'LAZZARINI MENDEZ MAYRA' },
                { id: '56', num: 'LOGISTICA Y DISTRIBUCION MOCTEZUMA SA DE CV' },
                { id: '57', num: 'LOPEZ CASTA—EDA FLOR EDITH' },
                { id: '58', num: 'MARTINEZ RESENDIZ JOSE ALFREDO' },
                { id: '59', num: 'MONTES DE OCA CABRERA JOSE LUIS' },
                { id: '60', num: 'MORA GARCIA CLAUDIA' },
                { id: '61', num: 'MORALES QUINTANA IGNACIO' },
                { id: '62', num: 'NOVABOX S DE RL DE CV' },
                { id: '63', num: 'NU—EZ HERRERA GUILLERMO' },
                { id: '64', num: 'ORGANIZACION K S A' },
                { id: '65', num: 'PEREZ HABIB RAFAEL' },
                { id: '66', num: 'PEREZ INFANTE HUGO EVARISTO' },
                { id: '67', num: 'RAMOS VELEZ NICANOR' },
                { id: '68', num: 'RENDON BARRADAS JORGE FARYD' },
                { id: '69', num: 'RODRIGUEZ BUTRON CARMELINA' },
                { id: '70', num: 'RODRIGUEZ MONTOR HOMERO AGUSTIN' },
                { id: '71', num: 'RODRIGUEZ ROBLES RAMON ISIDORO' },
                { id: '72', num: 'ROGERIO MARIANO AZCARRAGA MADERO' },
                { id: '73', num: 'ROMERO GINEZ ALEJANDRO' },
                { id: '74', num: 'ROMUALDO FERNANDEZ FRANCISCO VICTOR' },
                { id: '75', num: 'ROSELL ZANOTELLI ROSA ALMA' },
                { id: '76', num: 'SATELITES MEXICANOS SA DE CV (USD)' },
                { id: '77', num: 'SERVICIOS CORPORATIVOS ITC SA DE CV' },
                { id: '78', num: 'SOTO SOBREYRA Y SILVA IGNACIO' },
                { id: '79', num: 'STIRT' },
                { id: '80', num: 'STIRT (RENTA)' },
                { id: '81', num: 'TERAN TBWA SA DE CV' },
                { id: '82', num: 'TESORERIA DE LA FEDERACION' },
                { id: '83', num: 'TESORERIA DEL GOBIERNO DEL DISTRITO FEDERAL' },
                { id: '84', num: 'TESOROS INMOBILIARIOS SA DE CV (MAGNOCENTRO26)' },
                { id: '85', num: 'TREJO CASTORENA ALFREDO' },
                { id: '86', num: 'U-STORAGE POLANCO SA DE CV' },
                { id: '87', num: 'VAL COTA DIANA IBON' },
                { id: '88', num: 'VAMISE SA DE CV' },
                { id: '89', num: 'WEB SET SC (MN)' },
                { id: '90', num: 'AGUILAR CAMIN HECTOR MANUEL DE JESUS' },
                { id: '91', num: 'LEON CASTILLO MARIA DE LOURDES' },
                { id: '92', num: 'LOPEZ AGUSTIN ROBERTO' },
                { id: '93', num: 'PACHECO MANCERA ALONSO IMANOL' },
                { id: '94', num: 'RUEDA PLIEGO IRIS MINERVA' },
                { id: '95', num: 'INTELLIGENT NETWORKS FOR CRITICAL BUSINESS S.A. DE C.V.' },
                { id: '96', num: 'REYES RAMOS GILBERTO GEOVANNY' },
                { id: '97', num: 'INMEDIATA PUBLICIDAD, S.A. DE C.V.' },
                { id: '98', num: 'PAREDES MENDOZA RICARDO' },
                { id: '99', num: 'OPERADORA DE ESPECTACULOS LYNX S DE RL DE CV' },
                { id: '100', num: 'FUNDACION PRO EMPLEO PRODUCTIVO AC' },



            ]
        });

        proveedores.initialize();

        // PROVEEDOR
        if (App.isRTL()) {
            $('#typeahead_example_2').attr("dir", "rtl");
        }
        $('#typeahead_example_2').typeahead(null, {
            displayKey: 'num',
            hint: (App.isRTL() ? false : true),
            source: proveedores.ttAdapter()
        });


    }

    return {
        //main function to initiate the module
        init: function () {
            handleTwitterTypeahead();
            //handleTwitterTypeaheadModal();
        }
    };

}();

jQuery(document).ready(function() {    
   ComponentsTypeahead.init(); 
});