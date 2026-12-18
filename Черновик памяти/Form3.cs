using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Черновик_памяти
{
    public partial class Form3 : Form

    {
        private List<Question> allquestions;
        private List<Question> questions;
        private List<Question> questions1;
        private List<Question> questions2;
        private List<Question> questions3;
        private List<Question> questions4;
        private List<Question> questions5;
        private List<Question> questions6;
        private List<Question> questions7;
        private List<Question> questions8;
        private List<Question> questions9;
        private List<Question> questions10;
        private List<Question> questions11;
        private List<Question> questions12;
        private List<Question> questions13;
        private List<Question> questions14;
        private List<Question> questions15;
        private List<Question> questions16;
        private List<Question> questions17;
        private List<Question> questions18;
        private List<Question> questions19;
        private List<Question> questions20;
        private List<Question> questions21;
        private List<Question> questions22;
        private List<Question> questions23;
        private List<Question> questions24;
        private List<Question> questions25;
        private List<Question> questions26;
        private List<Question> questions27;
        private List<Question> questions28;
        private List<Question> questions29;
        private List<Question> questions30;
        private List<Question> questions31;
        private List<Question> questions32;
        private List<Question> questions33;
        private List<Question> questions34;
        private List<Question> questions35;
        private List<Question> questions36;
        private List<Question> questions37;
        private List<Question> questions38;
        private List<Question> questions39;
        private List<Question> questions40;
        private List<Question> questions41;
        private List<Question> questions42;
        private List<Question> questions43;
        private List<Question> questions44;
        private List<Question> questions45;
        private List<Question> questions46;
        private List<Question> questions47;
        private List<Question> questions48;

        private int currentQuestionIndex = 0;
        private int score = 0;
        private Button[] buttons;
        
        private Form2 _mainForm = null;
        public Form3(Form2 mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            if (MdiParent is Form1_roditel parent)
            {
                var existingForm2 = parent.MdiChildren.OfType<Form2>().FirstOrDefault();
                if (existingForm2 == null)
                {
                    MessageBox.Show("проёбана форма с деревом", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            buttons = new Button[] { button1, button2, button3, button4 };
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Tag = i; // Сохраняем номер кнопки в Tag
                buttons[i].Click += Button_Button_Click; // Подписываем на общее событие
            }
            InitQuestions();
            DisplayQuestion();
        }
        private void InitQuestions()
        {
            allquestions = new List<Question>();

            
            questions1 = new List<Question> { 
            // ===== ДОМ И КВАРТИРА =====
            new Question( "дом, здание fángzi(фанцзы)", "房子"),
            new Question( "дом, семья jiā(цзя)", "家"),
            new Question( "квартира gōngyù(гунъюй)", "公寓"),
            new Question( "комната fángjiān(фанцзянь)", "房间"),
            new Question( "дверь mén(мэнь)", "门"),
            new Question( "окно chuānghu(чуанху)", "窗户"),
            new Question( "стена qiáng(цян)", "墙"),
            new Question( "пол dìbǎn(дибань)", "地板"),
            new Question( "потолок tiānhuābǎn(тяньхуабань)", "天花板"),
            new Question( "крыша wūdǐng(удин)", "屋顶"),
            new Question( "лестница lóutī(лоути)", "楼梯"),
            new Question( "лифт diàntī(дяньти)", "电梯"),
            new Question( "подвал dìxiàshì(дисяши)", "地下室"),
            new Question( "балкон yángtái(янтай)", "阳台"),
            new Question( "мебель jiājù(цзяцзюй)", "家具"),
            new Question( "кровать chuáng(чуан)", "床"),
            new Question( "стол zhuōzi(чжоцзы)", "桌子"),
            new Question( "стул yǐzi(ицзы)", "椅子"),
            new Question( "диван shāfā(шафа)", "沙发"),
            new Question( "шкаф для одежды yīguì(игуй)", "衣柜"),
            new Question( "книжная полка shūjià(шуцзя)", "书架"),
            new Question( "лампа, свет dēng(дэн)", "灯"),
            new Question( "зеркало jìngzi(цзинцзы)", "镜子"),
            new Question( "ковёр dìtǎn(дитань)", "地毯"),
            new Question( "шторы chuānglián(чуанлянь)", "窗帘"),
            new Question( "обои qiángzhǐ(цянчжи)", "墙纸"),
            new Question( "ключ yàoshi(яоши)", "钥匙"),
            new Question( "замок suǒ(со)", "锁"),
            };
               questions2 = new List<Question> {             
               // ===== ЖИВОТНЫЕ =====
               new Question( "собака gǒu(гоу)", "狗"),
               new Question( "кошка māo(мао)", "猫"),
               new Question( "птица niǎo(няо)", "鸟"),
               new Question( "рыба yú(юй)", "鱼"),
               new Question( "лошадь mǎ(ма)", "马"),
               new Question( "корова, бык niú(ню)", "牛"),
               new Question( "овца, коза yáng(ян)", "羊"),
               new Question( "свинья zhū(чжу)", "猪"),
               new Question( "курица, петух jī(цзи)", "鸡"),
               new Question( "утка yā(я)", "鸭"),
               new Question( "гусь é(э)", "鹅"),
               new Question( "кролик tùzi(туцзы)", "兔子"),
               new Question( "мышь, крыса lǎoshǔ(лаошу)", "老鼠"),
               new Question( "тигр lǎohǔ(лаоху)", "老虎"),
               new Question( "лев shīzi(шицзы)", "狮子"),
               new Question( "медведь xióng(сюн)", "熊"),
               new Question( "волк láng(лан)", "狼"),
               new Question( "лиса húli(хули)", "狐狸"),
               new Question( "змея shé(шэ)", "蛇"),
               new Question( "дракон lóng(лун)", "龙"),
               new Question( "феникс fènghuáng(фэнхуан)", "凤凰"),
               new Question( "журавль hè(хэ)", "鹤"),
               new Question( "бабочка húdié(худе)", "蝴蝶"),

               };
               questions3 = new List<Question> {
               new Question( "еда, рис fàn(фань)", "饭"),
                new Question( "блюдо, овощи cài(цай)", "菜"),
                new Question( "мясо ròu(жоу)", "肉"),
                new Question( "говядина niúròu(нюжоу)", "牛肉"),
                new Question( "свинина zhūròu(чжужоу)", "猪肉"),
                new Question( "курица (мясо) jīròu(цзижоу)", "鸡肉"),
                new Question( "рыба yú(юй)", "鱼"),
                new Question( "креветка xiā(ся)", "虾"),
                new Question( "яйцо dàn(дань)", "蛋"),
                new Question( "тофу dòufu(доуфу)", "豆腐"),
                new Question( "лапша miàntiáo(мяньтяо)", "面条"),
                new Question( "рис (варёный) mǐfàn(мифань)", "米饭"),
                new Question( "суп tāng(тан)", "汤"),
                new Question( "паровой пирожок bāozi(баоцзы)", "包子"),
                new Question( "пельмени jiǎozi(цзяоцзы)", "饺子"),
                new Question( "хлеб miànbāo(мяньбао)", "面包"),
                new Question( "фрукты shuǐguǒ(шуйго)", "水果"),
                new Question( "яблоко píngguǒ(пинго)", "苹果"),
                new Question( "виноград pútao(путао)", "葡萄"),
                new Question( "арбуз xīguā(сигуа)", "西瓜"),
                new Question( "чай chá(ча)", "茶"),
                new Question( "кофе kāfēi(кафэй)", "咖啡"),
                new Question( "алкоголь, вино jiǔ(цзю)", "酒"),
                new Question( "вода shuǐ(шуй)", "水"),
                new Question( "молоко niúnǎi(нюнай)", "牛奶"),
                new Question( "сок guǒzhī(гочжи)", "果汁"),
                new Question( "сахар táng(тан)", "糖"),
                new Question( "соль yán(янь)", "盐"),
                new Question( "уксус cù(цу)", "醋"),
                new Question( "соевый соус jiàngyóu(цзянъю)", "酱油"),
                new Question( "перец чили làjiāo(лацзяо)", "辣椒"),
                // ===== СЛАДОСТИ =====
				new Question( "сладости (десерт) tián diǎn(тянь дянь)", "甜点"),
                new Question( "конфета táng guǒ(тан го)", "糖果"),
                new Question( "шоколад qiǎo kè lì(цяо кэ ли)", "巧克力"),
                new Question( "печенье bǐng gān(бин гань)", "饼干"),
                new Question( "торт dàn gāo(дань гао)", "蛋糕"),
                new Question( "пирожное dàn gāo(дань гао)", "蛋糕"),
                new Question( "мороженое bīng qí lín(бин ци линь)", "冰淇淋"),
                new Question( "медовый пирог fēng mì dàn gāo(фэн ми дань гао)", "蜂蜜蛋糕"),
                new Question( "рисовый пирог (няньгао) nián gāo(нянь гао)", "年糕"),
                new Question( "мармелад guǒ dòng(го дун)", "果冻"),
                new Question( "желе guǒ dòng(го дун)", "果冻"),
                new Question( "пастила guǒ dān(го дань)", "果丹"),
                new Question( "халва hā ěr wǎ(ха эр ва)", "哈尔瓦"),
                new Question( "нуга niú gā táng(ню га тан)", "牛轧糖"),
                new Question( "медовые конфеты mì táng(ми тан)", "蜜糖"),
                new Question( "леденцы bàng bàng táng(бан бан тан)", "棒棒糖"),
                new Question( "сахарная вата mián huā táng(мянь хуа тан)", "棉花糖"),
                new Question( "шоколадный батончик qiǎo kè lì bàng(цяо кэ ли бан)", "巧克力棒"),

                // ===== СУПЫ =====
				new Question( "суп tāng(тан)", "汤"),
                new Question( "бульон (мясной) ròu tāng(жоу тан)", "肉汤"),
                new Question( "куриный бульон jī tāng(цзи тан)", "鸡汤"),
                new Question( "рыбный суп yú tāng(юй тан)", "鱼汤"),
                new Question( "овощной суп shū cài tāng(шу цай тан)", "蔬菜汤"),
                new Question( "суп с лапшой miàn tāng(мянь тан)", "面汤"),
                new Question( "суп с тофу dòu fu tāng(доу фу тан)", "豆腐汤"),
                new Question( "суп с грибами mó gu tāng(мо гу тан)", "蘑菇汤"),
                new Question( "кисло-острый суп suān là tāng(суань ла тан)", "酸辣汤"),
                new Question( "суп с яйцом dàn huā tāng(дань хуа тан)", "蛋花汤"),
                new Question( "уха yú tāng(юй тан)", "鱼汤"),
                new Question( "борщ luó sòng tāng(ло сун тан)", "罗宋汤"),
                new Question( "суп-лапша с говядиной niú ròu miàn(ню жоу мянь)", "牛肉面"),
                new Question( "суп с вонтонами hún tun tāng(хунь тунь тан)", "馄饨汤"),
                new Question( "суп с пельменями jiǎo zi tāng(цзяо цзы тан)", "饺子汤"),

               };

               questions4 = new List<Question> {             
               // ===== ЦВЕТА =====
                new Question( "красный hóng(хун)", "红"),
                new Question( "оранжевый chéng(чэн)", "橙"),
                new Question( "жёлтый huáng(хуан)", "黄"),
                new Question( "зелёный lǜ(люй)", "绿"),
                new Question( "сине-зелёный, голубой qīng(цин)", "青"),
                new Question( "синий lán(лань)", "蓝"),
                new Question( "фиолетовый zǐ(цзы)", "紫"),
                new Question( "чёрный hēi(хэй)", "黑"),
                new Question( "белый bái(бай)", "白"),
                new Question( "серый huī(хуэй)", "灰"),
                new Question( "розовый fěn(фэнь)", "粉"),
                new Question( "серебряный yín(инь)", "银"),
                new Question( "золотой jīn(цзинь)", "金"),
                new Question( "коричневый zōng(цзун)", "棕"),
                new Question( "кофейный kāfēisè(кафэйсэ)", "咖啡色"),

               };
               questions5 = new List<Question>
               {
                 // ===== ОДЕЖДА =====
                new Question( "одежда yīfu(ифу)", "衣服"),
                new Question( "штаны, брюки kùzi(куцзы)", "裤子"),
                new Question( "юбка, платье qúnzi(цюньцзы)", "裙子"),
                new Question( "рубашка chènshān(чэньшань)", "衬衫"),
                new Question( "пальто, куртка wàitào(вайтао)", "外套"),
                new Question( "пальто dàyī(даи)", "大衣"),
                new Question( "свитер máoyī(маои)", "毛衣"),
                new Question( "обувь xiézi(сецзы)", "鞋子"),
                new Question( "носки wàzi(вацзы)", "袜子"),
                new Question( "шапка, шляпа màozi(маоцзы)", "帽子"),
                new Question( "шарф wéijīn(вэйцзинь)", "围巾"),
                new Question( "перчатки shǒutào(шоутао)", "手套"),
                new Question( "пояс, ремень yāodài(яодай)", "腰带"),
                new Question( "галстук lǐngdài(линдай)", "领带"),
                new Question( "пуговица niǔkòu(нюкоу)", "纽扣"),
                new Question( "карман kǒudài(коудай)", "口袋"),
                new Question( "рукав xiùzi(сюцзы)", "袖子"),
                new Question( "нижнее бельё nèiyī(нэйи)", "内衣"),
                new Question( "пижама shuìyī(шуйи)", "睡衣"),
                new Question( "форма, униформа zhìfú(чжифу)", "制服"),
                new Question( "доспехи kuījiǎ(куйцзя)", "盔甲"),
                new Question( "лёгкие доспехи qīngkǎi(цинкай)", "轻铠"),
                new Question( "длинный халат chángpáo(чанпао)", "长袍"),
                new Question( "плащ, накидка dǒupéng(доупэн)", "斗篷"),
                new Question( "вуаль miànshā(мяньша)", "面纱"),

               };
               questions6 = new List<Question>
               {
                  // ===== ТРАНСПОРТ =====
                new Question( "машина, повозка chē(чэ)", "车"),
                new Question( "автомобиль qìchē(цичэ)", "汽车"),
                new Question( "автобус gōngjiāochē(гунцзяочэ)", "公交车"),
                new Question( "такси chūzūchē(чуцзучэ)", "出租车"),
                new Question( "поезд huǒchē(хочэ)", "火车"),
                new Question( "метро dìtiě(дите)", "地铁"),
                new Question( "самолёт fēijī(фэйцзи)", "飞机"),
                new Question( "лодка, корабль chuán(чуань)", "船"),
                new Question( "велосипед zìxíngchē(цзысинчэ)", "自行车"),
                new Question( "мотоцикл mótuōchē(мотуочэ)", "摩托车"),
                new Question( "лошадь mǎ(ма)", "马"),
                new Question( "повозка mǎchē(мачэ)", "马车"),
                new Question( "паланкин jiàozi(цзяоцзы)", "轿子"),
                new Question( "меч jiàn(цзянь)", "剑"),
                new Question( "летающий меч fēijiàn(фэйцзянь)", "飞剑"),
                new Question( "дорога lù(лу)", "路"),
                new Question( "мост qiáo(цяо)", "桥"),
                new Question( "станция chēzhàn(чэчжань)", "车站"),
                new Question( "аэропорт jīchǎng(цзичан)", "机场"),
                new Question( "пристань mǎtóu(матоу)", "码头"),

               };
               questions7 = new List<Question>
               {
                  // ===== ПРОФЕССИИ =====
                new Question( "учитель lǎoshī(лаоши)", "老师"),
                new Question( "наставник shīfu(шифу)", "师父"),
                new Question( "почтенный учитель shīzūn(шицзунь)", "师尊"),
                new Question( "ученик xuéshēng(сюэшэн)", "学生"),
                new Question( "врач yīshēng(ишэн)", "医生"),
                new Question( "медсестра hùshi(хуши)", "护士"),
                new Question( "торговец shāngrén(шанжэнь)", "商人"),
                new Question( "хозяин лавки zhǎngguì(чжангуй)", "掌柜"),
                new Question( "крестьянин nóngmín(нунминь)", "农民"),
                new Question( "рабочий gōngrén(гунжэнь)", "工人"),
                new Question( "солдат shìbīng(шибин)", "士兵"),
                new Question( "генерал jiāngjūn(цзянцзюнь)", "将军"),             
                new Question( "глава школы zhǎngmén(чжанмэнь)", "掌门"),
                new Question( "ученик dìzǐ(дицзы)", "弟子"),
                new Question( "старейшина zhǎnglǎo(чжанлао)", "长老"),
                new Question( "даос dàoshi(даоши)", "道士"),
                new Question( "буддийский монах héshang(хэшан)", "和尚"),
                new Question( "учёный, студент shūshēng(шушэн)", "书生"),
                new Question( "художник huàjiā(хуацзя)", "画家"),
                new Question( "поэт shīrén(шижэнь)", "诗人"),
                new Question( "музыкант qínshī(циньши)", "琴师"),
                new Question( "повар chúshī(чушы)", "厨师"),
                new Question( "портной cáifeng(цайфэн)", "裁缝"),
                new Question( "кузнец tiějiàng(тецзян)", "铁匠"),

               };
               questions8 = new List<Question>
               {
                  // ===== ЧАСТИ ТЕЛА =====
                new Question( "тело shēntǐ(шэньти)", "身体"),
                new Question( "голова tóu(тоу)", "头"),
                new Question( "волосы tóufa(тоуфа)", "头发"),
                new Question( "лицо liǎn(лянь)", "脸"),
                new Question( "глаза yǎnjing(яньцзин)", "眼睛"),
                new Question( "брови méimao(мэймао)", "眉毛"),
                new Question( "нос bízi(бицзы)", "鼻子"),
                new Question( "рот zuǐ(цзуй)", "嘴"),
                new Question( "губы zuǐchún(цзуйчунь)", "嘴唇"),
                new Question( "зубы yáchǐ(ячи)", "牙齿"),
                new Question( "язык shétou(шэтоу)", "舌头"),
                new Question( "уши ěrduo(эрдо)", "耳朵"),
                new Question( "шея bózi(боцзы)", "脖子"),
                new Question( "плечи jiānbǎng(цзяньбан)", "肩膀"),
                new Question( "руки (от плеча) gēbo(гэбо)", "胳膊"),
                new Question( "рука (кисть) shǒu(шоу)", "手"),
                new Question( "пальцы shǒuzhǐ(шоучжи)", "手指"),
                new Question( "грудь xiōngkǒu(сюнкоу)", "胸口"),
                new Question( "спина bèi(бэй)", "背"),
                new Question( "поясница, талия yāo(яо)", "腰"),
                new Question( "живот dùzi(дуцзы)", "肚子"),
                new Question( "ноги tuǐ(туй)", "腿"),
                new Question( "ступня jiǎo(цзяо)", "脚"),
                new Question( "сердце (орган) xīnzàng(синьцзан)", "心脏"),
                new Question( "кровь xuè(сюэ)", "血"),
                new Question( "кости gǔtou(гутоу)", "骨头"),
                new Question( "кожа pífū(пифу)", "皮肤"),

               };
               questions9 = new List<Question>
               {
                  // ===== ЭМОЦИИ =====
                new Question( "любить ài(ай)", "爱"),
                new Question( "ненавидеть hèn(хэнь)", "恨"),
                new Question( "нравиться xǐhuān(сихуань)", "喜欢"),
                new Question( "не нравиться tǎoyàn(таоень)", "讨厌"),
                new Question( "радостный kāixīn(кайсинь)", "开心"),
                new Question( "грустный nánguò(наньго)", "难过"),
                new Question( "злиться shēngqì(шэнцы)", "生气"),
                new Question( "бояться hàipà(хайпа)", "害怕"),
                new Question( "беспокоиться dānxīn(даньсинь)", "担心"),
                new Question( "одинокий gūdú(гуду)", "孤独"),
                new Question( "печальный bēishāng(бэйшан)", "悲伤"),
                new Question( "страдание tòngkǔ(тунку)", "痛苦"),
                new Question( "гнев fènnù(фэнну)", "愤怒"),
                new Question( "удивление jīngyà(цзинъя)", "惊讶"),
                new Question( "нервничать jǐnzhāng(цзиньчжан)", "紧张"),
                new Question( "разочарование shīwàng(шиван)", "失望"),
                new Question( "отчаяние juéwàng(цзюэван)", "绝望"),
                new Question( "завидовать jídù(цзиду)", "嫉妒"),
                new Question( "сочувствие tóngqíng(тунцин)", "同情"),
                new Question( "быть тронутым gǎndòng(гундун)", "感动"),
                new Question( "довольный mǎnyì(маньи)", "满意"),
                new Question( "сожалеть hòuhuǐ(хоухуэй)", "后悔"),
                new Question( "беспомощность wúnài(унай)", "无奈"),
                new Question( "болеть сердцем xīnténg(синьтэн)", "心疼"),
                new Question( "обида и ненависть yuànhèn(юаньхэнь)", "怨恨"),
                new Question( "слепая любовь chīqíng(чицин)", "痴情"),
                new Question( "мягкосердечный xīnruǎn(синьжуань)", "心软"),
                new Question( "жестокосердный xīnhěn(синьхэнь)", "心狠"),

               };
               questions10 = new List<Question>
               {
                   // ===== ПОГОДА =====
                new Question( "погода tiānqì(тяньци)", "天气"),
                new Question( "ясный qíng(цин)", "晴"),
                new Question( "пасмурный yīn(инь)", "阴"),
                new Question( "дождь yǔ(юй)", "雨"),
                new Question( "снег xuě(сюэ)", "雪"),
                new Question( "ветер fēng(фэн)", "风"),
                new Question( "облако yún(юнь)", "云"),
                new Question( "туман wù(у)", "雾"),
                new Question( "гром léi(лэй)", "雷"),
                new Question( "молния shǎndiàn(шаньдянь)", "闪电"),
                new Question( "радуга cǎihóng(цайхун)", "彩虹"),
                new Question( "лёд bīng(бин)", "冰"),
                new Question( "иней shuāng(шуан)", "霜"),
                new Question( "роса lùshuǐ(лушуй)", "露水"),
                new Question( "солнце tàiyáng(тайян)", "太阳"),
                new Question( "луна yuèliang(юэлян)", "月亮"),
                new Question( "звёзды xīngxing(синсин)", "星星"),
                new Question( "небо tiānkōng(тянькун)", "天空"),
                new Question( "температура wēndù(вэньду)", "温度"),
                new Question( "жарко rè(жэ)", "热"),
                new Question( "холодно lěng(лэн)", "冷"),
                new Question( "тепло nuǎnhuo(нуаньхо)", "暖和"),
                new Question( "прохладно liángkuai(лянкуай)", "凉快"),
                new Question( "влажный cháoshī(чаоши)", "潮湿"),
                new Question( "сухой gānzào(ганьцзао)", "干燥"),
                new Question( "буря bàofēngyǔ(баофэнъюй)", "暴风雨"),
                new Question( "землетрясение dìzhèn(дичжэнь)", "地震"),
                new Question( "наводнение hóngshuǐ(хуншуй)", "洪水"),
                new Question( "засуха gānhàn(ганьхань)", "干旱"),

               };
               questions11 = new List<Question>
               {
                   // ===== ВРЕМЯ =====
                new Question( "время shíjiān(шицзянь)", "时间"),
                new Question( "год nián(нянь)", "年"),
                new Question( "месяц yuè(юэ)", "月"),
                new Question( "день rì(жи)", "日"),
                new Question( "день tiān(тянь)", "天"),
                new Question( "час xiǎoshí(сяоши)", "小时"),
                new Question( "минута fēnzhōng(фэньчжун)", "分钟"),
                new Question( "секунда miǎo(мяо)", "秒"),
                new Question( "утро zǎoshang(цзаошан)", "早上"),
                new Question( "первая половина дня shàngwǔ(шанъу)", "上午"),
                new Question( "полдень zhōngwǔ(чжунъу)", "中午"),
                new Question( "вторая половина дня xiàwǔ(сяъу)", "下午"),
                new Question( "вечер wǎnshang(ваньшан)", "晚上"),
                new Question( "полночь bànyè(банье)", "半夜"),
                new Question( "раннее утро língchén(линчэнь)", "凌晨"),
                new Question( "сумерки huánghūn(хуанхунь)", "黄昏"),
                new Question( "рассвет límíng(лимин)", "黎明"),
                new Question( "вчера zuótiān(цзотянь)", "昨天"),
                new Question( "сегодня jīntiān(цзиньтянь)", "今天"),
                new Question( "завтра míngtiān(минтянь)", "明天"),
                new Question( "послезавтра hòutiān(хоутянь)", "后天"),
                new Question( "позавчера qiántiān(цяньтянь)", "前天"),
                new Question( "сейчас xiànzài(сяньцзай)", "现在"),
                new Question( "прошлое guòqù(гоцюй)", "过去"),
                new Question( "будущее wèilái(вэйлай)", "未来"),
                new Question( "древность gǔdài(гудай)", "古代"),
                new Question( "современность xiàndài(сяньдай)", "现代"),
                new Question( "век, столетие shìjì(шицзи)", "世纪"),
                new Question( "эпоха, годы niándài(няньдай)", "年代"),
                new Question( "сезон jìjié(цзицзе)", "季节"),
                new Question( "весна chūn(чунь)", "春"),
                new Question( "лето xià(ся)", "夏"),
                new Question( "осень qiū(цю)", "秋"),
                new Question( "зима dōng(дун)", "冬"),

               };
               questions12 = new List<Question>
               {
                   // ===== ШКОЛА =====
                new Question( "школа xuéxiào(сюэсяо)", "学校"),
                new Question( "университет dàxué(дасюэ)", "大学"),
                new Question( "класс, аудитория jiàoshì(цзяоши)", "教室"),
                new Question( "библиотека túshūguǎn(тушугуань)", "图书馆"),
                new Question( "книга shū(шу)", "书"),
                new Question( "тетрадь běnzi(бэньцзы)", "本子"),
                new Question( "ручка, кисть bǐ(би)", "笔"),
                new Question( "кисть для каллиграфии máobǐ(маоби)", "毛笔"),
                new Question( "тушь mò(мо)", "墨"),
                new Question( "бумага zhǐ(чжи)", "纸"),
                new Question( "тушечница yàn(янь)", "砚"),
                new Question( "иероглиф zì(цзы)", "字"),
                new Question( "слово cí(цы)", "词"),
                new Question( "предложение jùzi(цзюйцзы)", "句子"),
                new Question( "текст, урок kèwén(кэвэнь)", "课文"),
                new Question( "домашнее задание zuòyè(цзое)", "作业"),
                new Question( "экзамен kǎoshì(каоши)", "考试"),
                new Question( "оценка, результат chéngjì(чэнцзи)", "成绩"),
                new Question( "знания zhīshi(чжиши)", "知识"),
                new Question( "учёность xuéwèn(сюэвэнь)", "学问"),
                new Question( "учиться xuéxí(сюэси)", "学习"),
                new Question( "повторять fùxí(фуси)", "复习"),
                new Question( "упражняться liànxí(ляньси)", "练习"),
                new Question( "заучивать наизусть bèisòng(бэйсун)", "背诵"),
                new Question( "переписывать chāoxiě(чаосе)", "抄写"),
                new Question( "переводить fānyì(фаньи)", "翻译"),
                new Question( "объяснять jiěshì(цзеши)", "解释"),
                new Question( "вопрос, проблема wèntí(вэньти)", "问题"),
                new Question( "ответ dá'àn(даань)", "答案"),
                new Question( "выпуск, окончание bìyè(бие)", "毕业"),

               };
               questions13 = new List<Question>
               {
                   // ===== МЕДИЦИНА =====
               new Question( "здоровье jiànkāng(цзянькан)", "健康"),
               new Question( "заболеть shēngbìng(шэнбин)", "生病"),
                new Question( "болезнь bìng(бин)", "病"),
                new Question( "лекарство yào(яо)", "药"),
                new Question( "мазь yàogāo(яогао)", "药膏"),
                new Question( "таблетка yàowán(яовань)", "药丸"),
                new Question( "рана shāngkǒu(шанкоу)", "伤口"),
                new Question( "шрам shāngbā(шанба)", "伤疤"),
                new Question( "кровь xuè(сюэ)", "血"),
                new Question( "боль tòng(тун)", "痛"),
                new Question( "болеть téng(тэн)", "疼"),
                new Question( "температура fāshāo(фашао)", "发烧"),
                new Question( "простуда gǎnmào(ганьмао)", "感冒"),
                new Question( "кашель késou(кэсоу)", "咳嗽"),
                new Question( "отравление zhòngdú(чжунду)", "中毒"),
                new Question( "противоядие jiěyào(цзеяо)", "解药"),
                new Question( "лечить zhìliáo(чжиляо)", "治疗"),
                new Question( "лечить yīzhì(ичжи)", "医治"),
                new Question( "диагностика zhěnduàn(чжэньдуань)", "诊断"),
                new Question( "пульсовая диагностика bǎmài(бамай)", "把脉"),
                new Question( "иглоукалывание zhēnjiǔ(чжэньцзю)", "针灸"),
                new Question( "травы cǎoyào(цаояо)", "草药"),
                new Question( "пилюля dānyào(данъяо)", "丹药"),
                new Question( "духовная сила línglì(линли)", "灵力"),
                new Question( "перевязать bāozā(баоцза)", "包扎"),
                new Question( "бинт bēngdài(бэндай)", "绷带"),
                new Question( "выздороветь quányù(цюаньюй)", "痊愈"),
                new Question( "восстановиться kāngfù(канфу)", "康复"),
                new Question( "смерть sǐwáng(сыван)", "死亡"),
                new Question( "труп shītǐ(шити)", "尸体"),

               };
               questions14 = new List<Question>
               {
                  // ===== СРАЖЕНИЯ =====
                new Question( "война zhànzhēng(чжаньчжэн)", "战争"),
                new Question( "воевать dǎzhàng(дачжан)", "打仗"),
                new Question( "армия jūnduì(цзюньдуй)", "军队"),
                new Question( "огромная армия dàjūn(дацзюнь)", "大军"),
                new Question( "солдат shìbīng(шибин)", "士兵"),
                new Question( "генерал jiāngjūn(цзянцзюнь)", "将军"),
                new Question( "военачальник jiànglǐng(цзянлин)", "将领"),
                new Question( "оружие wǔqì(уци)", "武器"),
                new Question( "меч jiàn(цзянь)", "剑"),
                new Question( "сабля, нож dāo(дао)", "刀"),
                new Question( "копьё, ружьё qiāng(цян)", "枪"),
                new Question( "луки и стрелы gōngjiàn(гунцзянь)", "弓箭"),
                new Question( "щит dùn(дунь)", "盾"),
                new Question( "доспехи kuījiǎ(куйцзя)", "盔甲"),
                new Question( "атаковать gōngjī(гунцзи)", "攻击"),
                new Question( "обороняться fángshǒu(фаншоу)", "防守"),
                new Question( "наступать jìngōng(цзиньгун)", "进攻"),
                new Question( "отступать chètuì(чэтуй)", "撤退"),
                new Question( "окружать bāowéi(баовэй)", "包围"),
                new Question( "засада máifú(майфу)", "埋伏"),
                new Question( "внезапное нападение tōuxí(тоуси)", "偷袭"),
                new Question( "бой, сражение zhàndòu(чжаньдоу)", "战斗"),
                new Question( "жестокая битва sīshā(сыша)", "厮杀"),
                new Question( "победа shènglì(шэнли)", "胜利"),
                new Question( "поражение shībài(шибай)", "失败"),
                new Question( "сдаться tóuxiáng(тоусян)", "投降"),
                new Question( "пленник fúlǔ(фулу)", "俘虏"),
                new Question( "поле боя zhànchǎng(чжаньчан)", "战场"),
                new Question( "сигнальный огонь fēnghuǒ(фэнхо)", "烽火"),
                new Question( "боевой рог hàojiǎo(хаоцзяо)", "号角"),
                new Question( "боевое знамя zhànqí(чжаньци)", "战旗"),
                new Question( "кровавая битва xuèzhàn(сюэчжань)", "血战"),
                new Question( "резня в городе túchéng(тучэн)", "屠城"),
                new Question( "месть fùchóu(фучоу)", "复仇"),
                new Question( "ненависть chóuhèn(чоухэнь)", "仇恨"),
                new Question( "враг dírén(дижэнь)", "敌人"),
                new Question( "союзник méngyǒu(мэнъю)", "盟友"),
                new Question( "предательство bèipàn(бэйпань)", "背叛"),
                new Question( "верность zhōngchéng(чжунчэн)", "忠诚"),
                new Question( "жертва xīshēng(сишэн)", "牺牲"),

               };
               questions15 = new List<Question>
               {
                   // ===== ЕДА (БЛЮДА) =====
                new Question( "блюдо cài(цай)", "菜"),
                new Question( "меню càidān(цайдань)", "菜单"),
                new Question( "жарить (быстро) chǎo(чао)", "炒"),
                new Question( "варить zhǔ(чжу)", "煮"),
                new Question( "готовить на пару zhēng(чжэн)", "蒸"),
                new Question( "жарить (на огне) kǎo(као)", "烤"),
                new Question( "жарить (в масле) zhá(чжа)", "炸"),
                new Question( "тушить dùn(дунь)", "炖"),
                new Question( "смешивать (салат) bàn(бань)", "拌"),
                new Question( "резать qiē(це)", "切"),
                new Question( "пельмени (сычуаньские) chāoshǒu(чаошоу)", "抄手"),
                new Question( "пельмени jiǎozi(цзяоцзы)", "饺子"),
                new Question( "паровой пирожок bāozi(баоцзы)", "包子"),
                new Question( "паровой хлеб mántou(маньтоу)", "馒头"),
                new Question( "лапша miàntiáo(мяньтяо)", "面条"),
                new Question( "варёный рис mǐfàn(мифань)", "米饭"),
                new Question( "каша (жидкая) zhōu(чжоу)", "粥"),
                new Question( "суп tāng(тан)", "汤"),
                new Question( "масляный чай-суп yóuchá(юча)", "油茶"),
                new Question( "тофу dòufu(доуфу)", "豆腐"),
                new Question( "мясо ròu(жоу)", "肉"),
                new Question( "рыба yú(юй)", "鱼"),
                new Question( "креветка xiā(ся)", "虾"),
                new Question( "курица jī(цзи)", "鸡"),
                new Question( "утка yā(я)", "鸭"),
                new Question( "яйцо dàn(дань)", "蛋"),
                new Question( "овощи shūcài(шуцай)", "蔬菜"),
                new Question( "фрукты shuǐguǒ(шуйго)", "水果"),
                new Question( "закуска, десерт diǎnxin(дяньсинь)", "点心"),
                new Question( "сахар, конфета táng(тан)", "糖"),
                new Question( "уксус cù(цу)", "醋"),
                new Question( "соевый соус jiàngyóu(цзянъю)", "酱油"),
                new Question( "соль yán(янь)", "盐"),
                new Question( "перец чили làjiāo(лацзяо)", "辣椒"),
                new Question( "чеснок suàn(суань)", "蒜"),
                new Question( "имбирь jiāng(цзян)", "姜"),
                new Question( "зелёный лук cōng(цун)", "葱"),
                // ===== БЛЮДА ИЗ ЯИЦ =====
				new Question( "яйцо jī dàn(цзи дань)", "鸡蛋"),
                new Question( "куриное яйцо jī dàn(цзи дань)", "鸡蛋"),
                new Question( "утиное яйцо yā dàn(я дань)", "鸭蛋"),
                new Question( "перепелиное яйцо ān chún dàn(ань чунь дань)", "鹌鹑蛋"),
                new Question( "яичница-глазунья jiān dàn(цзянь дань)", "煎蛋"),
                new Question( "омлет dàn bǐng(дань бин)", "蛋饼"),
                new Question( "яйцо-пашот shuǐ bō dàn(шуй бо дань)", "水波蛋"),
                new Question( "варёное яйцо zhǔ dàn(чжу дань)", "煮蛋"),
                new Question( "яйцо всмятку táng xīn dàn(тан синь дань)", "溏心蛋"),
                new Question( "яйцо вкрутую quán shú dàn(цюань шу дань)", "全熟蛋"),
                new Question( "яичный суп dàn huā tāng(дань хуа тан)", "蛋花汤"),
                new Question( "яичный рулет dàn juǎn(дань цзюань)", "蛋卷"),
                new Question( "яичный пирог dàn gāo(дань гао)", "蛋糕"),
                new Question( "яичный блин dàn bǐng(дань бин)", "蛋饼"),
                new Question( "солёное яйцо xián dàn(сянь дань)", "咸蛋"),
                new Question( "столетнее яйцо (пидань) pí dàn(пи дань)", "皮蛋"),
                new Question( "яйцо с чаем (чайное яйцо) chá yè dàn(ча е дань)", "茶叶蛋"),
                new Question( "яйцо с помидорами xī hóng shì chǎo dàn(си хун ши чао дань)", "西红柿炒蛋"),
                new Question( "яичница с зеленью cōng huā chǎo dàn(цун хуа чао дань)", "葱花炒蛋"),
                new Question( "яйцо с луком-пореем jiǔ cài chǎo dàn(цзю цай чао дань)", "韭菜炒蛋"),
                // ===== РИСОВЫЕ СЛАДОСТИ =====
				new Question( "рисовый пирог (няньгао) nián gāo(нянь гао)", "年糕"),
                new Question( "рисовые колобки (танъюань) tāng yuán(тан юань)", "汤圆"),
                new Question( "рисовые шарики (юаньсяо) yuán xiāo(юань сяо)", "元宵"),
                new Question( "рисовый пирог на пару (мигао) mǐ gāo(ми гао)", "米糕"),
                new Question( "сладкий рисовый пудинг (бабаофань) bā bǎo fàn(ба бао фань)", "八宝饭"),
                new Question( "рисовые конфеты (мальта) mài yá táng(май я тан)", "麦芽糖"),
                new Question( "рисовое печенье (сэньбинь) xuě bǐng(сюэ бин)", "雪饼"),
                new Question( "рисовые хлопья (гуацзы) guō bā(го ба)", "锅巴"),
                new Question( "сладкая рисовая каша (чжоу) zhōu(чжоу)", "粥"),
                new Question( "рисовый пудинг с манго (манго помло) máng guǒ nuò mǐ fàn(ман го но ми фань)", "芒果糯米饭"),
                new Question( "клейкий рис с финиками zòng zi(цзун цзы)", "粽子"),
                new Question( "рисовые шарики в сиропе (таншуй) táng shuǐ(тан шуй)", "糖水"),
                new Question( "рисовый торт с османтусом guì huā gāo(гуй хуа гао)", "桂花糕"),
                new Question( "рисовые конфеты с кунжутом zhī ma táng(чжи ма тан)", "芝麻糖"),
                new Question( "рисовое мороженое mǐ bīng qí lín(ми бин ци линь)", "米冰淇淋"),

               };
               questions16 = new List<Question>
               {
                  // ===== НАПИТКИ =====
               				new Question( "вода shuǐ(шуй)", "水"),
                new Question( "чай chá(ча)", "茶"),
                new Question( "зелёный чай lǜchá(люйча)", "绿茶"),
                new Question( "чёрный чай hóngchá(хунча)", "红茶"),
                new Question( "цветочный чай huāchá(хуача)", "花茶"),
                new Question( "кофе kāfēi(кафэй)", "咖啡"),
                new Question( "молоко niúnǎi(нюнай)", "牛奶"),
                new Question( "сок guǒzhī(гочжи)", "果汁"),
                new Question( "алкоголь, вино jiǔ(цзю)", "酒"),
                new Question( "крепкий алкоголь báijiǔ(байцзю)", "白酒"),
                new Question( "вино «Белый цветок груши» líhuābái(лихуабай)", "梨花白"),
                new Question( "виноградное вино pútaojiǔ(путаоцзю)", "葡萄酒"),
                new Question( "пиво píjiǔ(пицзю)", "啤酒"),
                new Question( "суп (жидкий) tāng(тан)", "汤"),
                new Question( "жидкая каша zhōu(чжоу)", "粥"),
                new Question( "соевое молоко dòujiāng(доуцзян)", "豆浆"),
                new Question( "напиток из сливы suānméitāng(суаньмэйтан)", "酸梅汤"),
                new Question( "мёд fēngmì(фэнми)", "蜂蜜"),
                new Question( "лёд bīng(бин)", "冰"),
                new Question( "чашка, стакан bēizi(бэйцзы)", "杯子"),
                new Question( "чайник cháhú(чаху)", "茶壶"),
                new Question( "винный сосуд jiǔhú(цзюху)", "酒壶"),
                new Question( "пиала, чаша wǎn(вань)", "碗"),
                new Question( "тарелка pánzi(паньцзы)", "盘子"),
                new Question( "палочки kuàizi(куайцзы)", "筷子"),
                new Question( "ложка sháozi(шаоцзы)", "勺子"),
                new Question( "нож dāo(дао)", "刀"),
                new Question( "вилка chāzi(чацзы)", "叉子"),
// ===== БЕЗАЛКОГОЛЬНЫЕ =====
				new Question( "горячая вода rè shuǐ(жэ шуй)", "热水"),
                new Question( "холодная вода liáng shuǐ(лян шуй)", "凉水"),
                new Question( "кипяток kāi shuǐ(кай шуй)", "开水"),
                new Question( "минеральная вода kuàng quán shuǐ(куан цюань шуй)", "矿泉水"),
                new Question( "зелёный чай lǜ chá(люй ча)", "绿茶"),
                new Question( "чёрный чай hóng chá(хун ча)", "红茶"),
                new Question( "цветочный чай huā chá(хуа ча)", "花茶"),
                new Question( "чай с молоком nǎi chá(най ча)", "奶茶"),
                new Question( "пузырьковый чай (бабл-ти) zhēn zhū nǎi chá(чжэнь чжу най ча)", "珍珠奶茶"),
                new Question( "кофе kā fēi(ка фэй)", "咖啡"),
                new Question( "сок guǒ zhī(го чжи)", "果汁"),
                new Question( "апельсиновый сок chéng zhī(чэн чжи)", "橙汁"),
                new Question( "яблочный сок píng guǒ zhī(пин го чжи)", "苹果汁"),
                new Question( "молоко niú nǎi(ню най)", "牛奶"),
                new Question( "соевое молоко dòu jiāng(доу цзян)", "豆浆"),
                new Question( "лимонад níng méng shuǐ(нин мэн шуй)", "柠檬水"),
                new Question( "газировка qì shuǐ(ци шуй)", "汽水"),
                new Question( "кола kě lè(кэ лэ)", "可乐"),
                new Question( "спрайт xuě bì(сюэ би)", "雪碧"),
                new Question( "энергетик néng liàng yǐn liào(нэн лян инь ляо)", "能量饮料"),

// ===== АЛКОГОЛЬНЫЕ =====
				new Question( "алкоголь jiǔ(цзю)", "酒"),
                new Question( "вино (виноградное) pú tao jiǔ(пу тао цзю)", "葡萄酒"),
                new Question( "красное вино hóng pú tao jiǔ(хун пу тао цзю)", "红葡萄酒"),
                new Question( "белое вино bái pú tao jiǔ(бай пу тао цзю)", "白葡萄酒"),
                new Question( "водка bái jiǔ(бай цзю)", "白酒"),
                new Question( "рисовое вино mǐ jiǔ(ми цзю)", "米酒"),
                new Question( "ликёр lì kǒu jiǔ(ли коу цзю)", "利口酒"),
                new Question( "коктейль jī wěi jiǔ(цзи вэй цзю)", "鸡尾酒"),
                new Question( "шампанское xiāng bīn(сян бинь)", "香槟"),
                new Question( "саке qīng jiǔ(цин цзю)", "清酒"),

               };
               questions17 = new List<Question>
               {
                  // ===== МУЗЫКА =====
                new Question( "музыка yīnyuè(иньюэ)", "音乐"),
                new Question( "песня gē(гэ)", "歌"),
                new Question( "звук, голос shēngyīn(шэнъинь)", "声音"),
                new Question( "цинь (струнный инструмент) qín(цинь)", "琴"),
                new Question( "гуцинь (древняя цитра) gǔqín(гуцинь)", "古琴"),
                new Question( "пипа (лютня) pípá(пипа)", "琵琶"),
                new Question( "чжэн (гусли) zhēng(чжэн)", "筝"),
                new Question( "флейта dízi(дицзы)", "笛子"),
                new Question( "сяо (продольная флейта) xiāo(сяо)", "箫"),
                new Question( "барабан gǔ(гу)", "鼓"),
                new Question( "колокол zhōng(чжун)", "钟"),
                new Question( "колокольчик líng(лин)", "铃"),
                new Question( "струна xián(сянь)", "弦"),
                new Question( "мелодия qǔ(цюй)", "曲"),
                new Question( "тон, мелодия diào(дяо)", "调"),
                new Question( "ритм jiézòu(цзецзоу)", "节奏"),
                new Question( "мелодия xuánlǜ(сюаньлюй)", "旋律"),
                new Question( "гармония héshēng(хэшэн)", "和声"),
                new Question( "соло dúzòu(дуцзоу)", "独奏"),
                new Question( "хор héchàng(хэчан)", "合唱"),
                new Question( "танец wǔdǎo(удао)", "舞蹈"),
                new Question( "танец wǔ(у)", "舞"),
                new Question( "театр, драма xìjù(сицзюй)", "戏剧"),
                new Question( "спектакль xì(си)", "戏"),
                new Question( "выступление biǎoyǎn(бяоень)", "表演"),
                new Question( "зрители guānzhòng(гуаньчжун)", "观众"),
                new Question( "сцена wǔtái(утай)", "舞台"),
                new Question( "музыкальный инструмент yuèqì(юэци)", "乐器"),

               };
               questions18 = new List<Question>
               {
                  // ===== РЕЛИГИЯ =====
                new Question( "бог, дух shén(шэнь)", "神"),
                new Question( "бессмертный xiān(сянь)", "仙"),
                new Question( "будда fó(фо)", "佛"),
                new Question( "бодхисаттва púsà(пуса)", "菩萨"),
                new Question( "дао, путь dào(дао)", "道"),
                new Question( "небо tiān(тянь)", "天"),
                new Question( "земля dì(ди)", "地"),
                new Question( "призрак guǐ(гуй)", "鬼"),
                new Question( "душа hún(хунь)", "魂"),
                new Question( "душа (животная) pò(по)", "魄"),
                new Question( "дух, душа líng(лин)", "灵"),
                new Question( "загробный мир yīnjiān(иньцзянь)", "阴间"),
                new Question( "мир живых yángjiān(янцзянь)", "阳间"),
                new Question( "ад dìyù(диюй)", "地狱"),
                new Question( "рай tiāntáng(тяньтан)", "天堂"),
                new Question( "реинкарнация lúnhuí(луньхуэй)", "轮回"),
                new Question( "перерождение zhuǎnshì(чжуаньши)", "转世"),
                new Question( "возрождение chóngshēng(чуншэн)", "重生"),
                new Question( "культивация xiūliàn(сюлянь)", "修炼"),
                new Question( "культивация бессмертия xiūxiān(сюсянь)", "修仙"),
                new Question( "духовная сила línglì(линли)", "灵力"),
                new Question( "магия fǎshù(фашу)", "法术"),
                new Question( "талисман fú(фу)", "符"),
                new Question( "заклинание zhòu(чжоу)", "咒"),
                new Question( "барьер jiéjiè(цзецзе)", "结界"),
                new Question( "формация zhènfǎ(чжэньфа)", "阵法"),
                new Question( "пилюля dānyào(данъяо)", "丹药"),
                new Question( "магический артефакт fǎbǎo(фабао)", "法宝"),
                new Question( "божественное оружие shénqì(шэньци)", "神器"),
                new Question( "поклоняться jìbài(цзибай)", "祭拜"),
                new Question( "благовония xiānghuǒ(сянхо)", "香火"),
                new Question( "храм miào(мяо)", "庙"),
                new Question( "монастырь sì(сы)", "寺"),
                new Question( "родовой храм cítáng(цытан)", "祠堂"),
                new Question( "подносить gòng(гун)", "供"),
                new Question( "кланяться bài(бай)", "拜"),
                new Question( "молиться qídǎo(цидао)", "祈祷"),
                new Question( "судьба mìngyùn(минъюнь)", "命运"),
                new Question( "судьба (связь) yuánfèn(юаньфэнь)", "缘分"),
                new Question( "карма yīnguǒ(иньго)", "因果"),
                new Question( "возмездие bàoyìng(баоин)", "报应"),
                new Question( "заслуги gōngdé(гундэ)", "功德"),
                new Question( "грех zuìniè(цзуйне)", "罪孽"),
                new Question( "искупление jiùshú(цзюшу)", "救赎"),
                new Question( "милосердие cíbēi(цыбэй)", "慈悲"),
                new Question( "добро и зло shàn'è(шаньэ)", "善恶"),

               };
               questions19 = new List<Question>
               {
                   // ===== СЯНЬСЯ-ТЕРМИНЫ =====
                new Question( "культивация истины xiūzhēn(сючжэнь)", "修真"),
                new Question( "культивация бессмертия xiūxiān(сюсянь)", "修仙"),
                new Question( "культивация xiūliàn(сюлянь)", "修炼"),
                new Question( "уровень культивации xiūwéi(сювэй)", "修为"),
                new Question( "духовная сила línglì(линли)", "灵力"),
                new Question( "магия fǎshù(фашу)", "法术"),
                new Question( "барьер jiéjiè(цзецзе)", "结界"),
                new Question( "формация zhènfǎ(чжэньфа)", "阵法"),
                new Question( "талисман и заклинание fúzhòu(фучжоу)", "符咒"),
                new Question( "пилюля dānyào(данъяо)", "丹药"),
                new Question( "магический артефакт fǎbǎo(фабао)", "法宝"),
                new Question( "божественное оружие shénqì(шэньци)", "神器"),
                new Question( "меч jiàn(цзянь)", "剑"),
                new Question( "летающий меч fēijiàn(фэйцзянь)", "飞剑"),
                new Question( "сабля dāo(дао)", "刀"),
                new Question( "ивовая лоза liǔténg(лютэн)", "柳藤"),
                new Question( "прохождение испытания dùjié(дуцзе)", "渡劫"),
                new Question( "вознесение fēishēng(фэйшэн)", "飞升"),
                new Question( "внутренний демон xīnmó(синьмо)", "心魔"),
                new Question( "сойти с ума от культивации zǒuhuǒrùmó(цзоухо жумо)", "走火入魔"),
                new Question( "меридианы jīngmài(цзинмай)", "经脉"),
                new Question( "даньтянь dāntián(даньтянь)", "丹田"),
                new Question( "энергия ци qì(ци)", "气"),
                new Question( "духовное ядро línghé(линхэ)", "灵核"),
                new Question( "закладка фундамента zhùjī(чжуцзи)", "筑基"),
                new Question( "золотая пилюля jīndān(цзиньдань)", "金丹"),
                new Question( "душа-младенец yuányīng(юаньин)", "元婴"),
                new Question( "превращение в духа huàshén(хуашэнь)", "化神"),
                new Question( "бессмертный xiānrén(сяньжэнь)", "仙人"),
                new Question( "школа бессмертных xiānmén(сяньмэнь)", "仙门"),
                new Question( "школа, секта ménpài(мэньпай)", "门派"),
                new Question( "глава школы zhǎngmén(чжанмэнь)", "掌门"),
                new Question( "старейшина zhǎnglǎo(чжанлао)", "长老"),
                new Question( "ученик dìzǐ(дицзы)", "弟子"),
                new Question( "ученик túdì(туди)", "徒弟"),
                new Question( "почтенный учитель shīzūn(шицзунь)", "师尊"),
                new Question( "наставник shīfu(шифу)", "师父"),
                new Question( "родная школа shīmén(шимень)", "师门"),
                new Question( "старший брат по школе shīxiōng(шисюн)", "师兄"),
                new Question( "младший брат по школе shīdì(шиди)", "师弟"),
                new Question( "старшая сестра по школе shījiě(шицзе)", "师姐"),
                new Question( "младшая сестра по школе shīmèi(шимэй)", "师妹"),
                new Question( "глава союза méngzhǔ(мэнчжу)", "盟主"),
                new Question( "Владыка, попирающий бессмертных Tà Xiān Jūn(та сянь цзюнь)", "踏仙君"),
                new Question( "демон mó(мо)", "魔"),
                new Question( "оборотень, демон yāo(яо)", "妖"),
                new Question( "призрак guǐ(гуй)", "鬼"),
                new Question( "монстр guài(гуай)", "怪"),
                new Question( "зверь shòu(шоу)", "兽"),
                new Question( "духовный зверь língshòu(линшоу)", "灵兽"),
                new Question( "свирепый зверь xiōngshòu(сюншоу)", "凶兽"),

               };
               questions20 = new List<Question>
               {
                   // ===== ПРИРОДА И РАСТЕНИЯ =====
                new Question( "дерево shù(шу)", "树"),
                new Question( "лес sēnlín(сэньлинь)", "森林"),
                new Question( "джунгли cónglín(цунлинь)", "丛林"),
                new Question( "куст guànmù(гуаньму)", "灌木"),
                new Question( "цветок huā(хуа)", "花"),
                new Question( "трава cǎo(цао)", "草"),
                new Question( "лист yèzi(ецзы)", "叶子"),
                new Question( "ветка shùzhī(шучжи)", "树枝"),
                new Question( "корень shùgēn(шугэнь)", "树根"),
                new Question( "семя zhǒngzi(чжунцзы)", "种子"),
                new Question( "бамбук zhúzi(чжуцзы)", "竹子"),
                new Question( "сосна sōngshù(суншу)", "松树"),
                new Question( "ива liǔshù(люшу)", "柳树"),
                new Question( "персиковое дерево táoshù(таошу)", "桃树"),
                new Question( "цветок сливы méihuā(мэйхуа)", "梅花"),
                new Question( "орхидея lánhuā(ланьхуа)", "兰花"),
                new Question( "хризантема júhuā(цзюйхуа)", "菊花"),
                new Question( "лотос héhuā(хэхуа)", "荷花"),

               };
               questions21 = new List<Question>
               {
                   // ===== ФИНАНСЫ =====
                new Question( "деньги qián(цянь)", "钱"),
                new Question( "серебро (деньги) yínzi(иньцзы)", "银子"),
                new Question( "золото jīnzi(цзиньцзы)", "金子"),
                new Question( "медные монеты tóngqián(тунцянь)", "铜钱"),
                new Question( "слиток серебра yuánbǎo(юаньбао)", "元宝"),
                new Question( "драгоценности zhūbǎo(чжубао)", "珠宝"),
                new Question( "украшения shǒushì(шоуши)", "首饰"),
                new Question( "жемчуг zhēnzhū(чжэньчжу)", "珍珠"),
                new Question( "нефрит (зелёный) fěicuì(фэйцуй)", "翡翠"),
                new Question( "нефрит yù(юй)", "玉"),
                new Question( "золотой браслет jīn shǒuchuàn(цзинь шоучуань)", "金手钏"),
                new Question( "серебро (деньги) yínliǎng(иньлян)", "银两"),
                new Question( "богатство cáifù(цайфу)", "财富"),
                new Question( "имущество cáichǎn(цайчань)", "财产"),
                new Question( "богатый yǒuqián(юцянь)", "有钱"),
                new Question( "бедный pínqióng(пиньцюн)", "贫穷"),
                new Question( "богатый торговец fùshāng(фушан)", "富商"),
                new Question( "торговец shāngrén(шанжэнь)", "商人"),
                new Question( "торговля mǎimài(маймай)", "买卖"),
                new Question( "бизнес shēngyi(шэнъи)", "生意"),
                new Question( "цена jiàgé(цзягэ)", "价格"),
                new Question( "дешёвый piányi(пяньи)", "便宜"),
                new Question( "дорогой guì(гуй)", "贵"),
                new Question( "покупать mǎi(май)", "买"),
                new Question( "продавать mài(май)", "卖"),
                new Question( "платить fùqián(фуцянь)", "付钱"),
                new Question( "давать сдачу zhǎoqián(чжаоцянь)", "找钱"),
                new Question( "одалживать деньги jièqián(цзецянь)", "借钱"),
                new Question( "возвращать деньги huánqián(хуаньцянь)", "还钱"),
                new Question( "быть должным qiànqián(цяньцянь)", "欠钱"),
                new Question( "красть tōu(тоу)", "偷"),
                new Question( "грабить qiǎng(цян)", "抢"),
                new Question( "украденное zāngwù(цзанъу)", "赃物"),
                new Question( "выкупить себя shúshēn(шушэнь)", "赎身"),
                new Question( "зарабатывать zhuànqián(чжуаньцянь)", "赚钱"),
                new Question( "тратить деньги huāqián(хуацянь)", "花钱"),
                new Question( "экономить shěngqián(шэнцянь)", "省钱"),
                new Question( "тратить впустую làngfèi(ланфэй)", "浪费"),
                new Question( "долг zhài(чжай)", "债"),
                new Question( "проценты lìxī(лиси)", "利息"),

               };
               questions22 = new List<Question>
               {
                   // ===== ПУТЕШЕСТВИЯ =====
                new Question( "путешествие lǚxíng(люйсин)", "旅行"),
                new Question( "туризм lǚyóu(люйю)", "旅游"),
                new Question( "отправляться chūfā(чуфа)", "出发"),
                new Question( "прибывать dàodá(даода)", "到达"),
                new Question( "уезжать líkāi(ликай)", "离开"),
                new Question( "возвращаться huílái(хуэйлай)", "回来"),
                new Question( "возвращаться (туда) huíqù(хуэйцюй)", "回去"),
                new Question( "место отправления chūfādì(чуфади)", "出发地"),
                new Question( "место назначения mùdìdì(мудиди)", "目的地"),
                new Question( "маршрут lùxiàn(лусянь)", "路线"),
                new Question( "направление fāngxiàng(фансян)", "方向"),
                new Question( "карта dìtú(диту)", "地图"),
                new Question( "багаж xíngli(синли)", "行李"),
                new Question( "рюкзак bēibāo(бэйбао)", "背包"),
                new Question( "билет на поезд chēpiào(чэпяо)", "车票"),
                new Question( "авиабилет jīpiào(цзипяо)", "机票"),
                new Question( "билет на корабль chuánpiào(чуаньпяо)", "船票"),
                new Question( "паспорт hùzhào(хучжао)", "护照"),
                new Question( "виза qiānzhèng(цяньчжэн)", "签证"),
                new Question( "постоялый двор kèzhàn(кэчжань)", "客栈"),
                new Question( "гостиница lǚguǎn(люйгуань)", "旅馆"),
                new Question( "почтовая станция yìzhàn(ичжань)", "驿站"),
                new Question( "постоялый двор yìguǎn(игуань)", "驿馆"),
                new Question( "проводник xiàngdǎo(сяндао)", "向导"),
                new Question( "заблудиться mílù(милу)", "迷路"),
                new Question( "спрашивать дорогу wènlù(вэньлу)", "问路"),
                new Question( "вести, показывать дорогу dàilù(дайлу)", "带路"),
                new Question( "исследовать tànxiǎn(таньсянь)", "探险"),
                new Question( "рисковать màoxiǎn(маосянь)", "冒险"),
                new Question( "дальнее путешествие yuǎnxíng(юаньсин)", "远行"),
                new Question( "обратный путь guītú(гуйту)", "归途"),
                new Question( "по пути yántú(яньту)", "沿途"),
                new Question( "пейзаж fēngjǐng(фэнцзин)", "风景"),
                new Question( "горы и воды (пейзаж) shānshuǐ(шаньшуй)", "山水"),
                new Question( "достопримечательность míngshèng(миншэн)", "名胜"),
                new Question( "древние памятники gǔjì(гуцзи)", "古迹"),


               };
               questions23 = new List<Question>
               {
                  // ===== ОРУЖИЕ =====
                new Question( "оружие wǔqì(уци)", "武器"),
                new Question( "меч jiàn(цзянь)", "剑"),
                new Question( "сабля, нож dāo(дао)", "刀"),
                new Question( "копьё, ружьё qiāng(цян)", "枪"),
                new Question( "луки и стрелы gōngjiàn(гунцзянь)", "弓箭"),
                new Question( "щит dùn(дунь)", "盾"),
                new Question( "доспехи kuījiǎ(куйцзя)", "盔甲"),
                new Question( "лёгкие доспехи qīngkǎi(цинкай)", "轻铠"),
                new Question( "ивовая лоза liǔténg(лютэн)", "柳藤"),               
                new Question( "магический артефакт fǎbǎo(фабао)", "法宝"),
                new Question( "божественное оружие shénqì(шэньци)", "神器"),
                new Question( "скрытое оружие ànqì(аньци)", "暗器"),
                new Question( "стрела из рукава xiùjiàn(сюцзянь)", "袖箭"),
                new Question( "арбалет nǔ(ну)", "弩"),
                new Question( "кнут, плеть biān(бянь)", "鞭"),
                new Question( "посох zhàng(чжан)", "杖"),
                new Question( "веер shàn(шань)", "扇"),
                new Question( "техника меча jiànfǎ(цзяньфа)", "剑法"),
                new Question( "техника сабли dāofǎ(даофа)", "刀法"),
                new Question( "техника кулака quánfǎ(цюаньфа)", "拳法"),
                new Question( "лёгкая походка qīnggōng(цингун)", "轻功"),
                new Question( "внутренняя энергия nèigōng(нэйгун)", "内功"),
                new Question( "внешняя техника wàigōng(вайгун)", "外功"),
                new Question( "приём, движение zhāoshì(чжаоши)", "招式"),
                new Question( "атака gōngjī(гунцзи)", "攻击"),
                new Question( "защита fángyù(фанъюй)", "防御"),
                new Question( "уклонение shǎnbì(шаньби)", "闪避"),
                new Question( "контратака fǎnjī(фаньцзи)", "反击"),
                new Question( "аура меча jiànqì(цзяньци)", "剑气"),
                new Question( "блеск сабли dāoguāng(даогуан)", "刀光"),
                new Question( "тень меча jiànyǐng(цзяньин)", "剑影"),
                new Question( "аура убийства shāqì(шаци)", "杀气"),
                new Question( "боевой дух zhànyì(чжаньи)", "战意"),
                new Question( "магическая сила fǎlì(фали)", "法力"),
                new Question( "духовная сила línglì(линли)", "灵力"),
                new Question( "уровень культивации xiūwéi(сювэй)", "修为"),
                new Question( "уровень, состояние jìngjiè(цзинцзе)", "境界"),
                new Question( "прорыв tūpò(тупо)", "突破"),
                new Question( "постижение lǐngwù(линъу)", "领悟"),


               };
               questions24 = new List<Question>
               {
                  // ===== ТИТУЛЫ =====
                new Question( "император huángdì(хуанди)", "皇帝"),
                new Question( "Ваше Величество bìxià(бися)", "陛下"),
                new Question( "императрица huánghòu(хуанхоу)", "皇后"),
                new Question( "наследный принц tàizǐ(тайцзы)", "太子"),
                new Question( "Ваше Высочество diànxià(дянься)", "殿下"),
                new Question( "правитель, государь jūnwáng(цзюньван)", "君王"),
                new Question( "император, монарх dìwáng(диван)", "帝王"),
                new Question( "монарх jūnzhǔ(цзюньчжу)", "君主"),
                new Question( "Его Величество император huángdì bìxià(хуанди бися)", "皇帝陛下"),
                new Question( "повелитель zūnzhǔ(цзуньчжу)", "尊主"),
                new Question( "глава школы zhǎngmén(чжанмэнь)", "掌门"),
                new Question( "старейшина zhǎnglǎo(чжанлао)", "长老"),
                new Question( "глава союза méngzhǔ(мэнчжу)", "盟主"),
                new Question( "бессмертный владыка xiānzūn(сяньцзунь)", "仙尊"),
                new Question( "великий мастер zōngshī(цзунши)", "宗师"),
                new Question( "молодой господин gōngzǐ(гунцзы)", "公子"),
                new Question( "молодой господин shàoye(шаое)", "少爷"),
                new Question( "молодая госпожа xiǎojiě(сяоцзе)", "小姐"),
                new Question( "госпожа, жена fūren(фужэнь)", "夫人"),
                new Question( "ваша милость dàren(дарэнь)", "大人"),
                new Question( "старший, предшественник qiánbèi(цяньбэй)", "前辈"),
                new Question( "младший wǎnbèi(ваньбэй)", "晚辈"),
                new Question( "наставник shīfu(шифу)", "师父"),
                new Question( "почтенный учитель shīzūn(шицзунь)", "师尊"),
                new Question( "старший брат по школе shīxiōng(шисюн)", "师兄"),
                new Question( "младший брат по школе shīdì(шиди)", "师弟"),
                new Question( "старшая сестра по школе shījiě(шицзе)", "师姐"),
                new Question( "младшая сестра по школе shīmèi(шимэй)", "师妹"),
                new Question( "ученик dìzǐ(дицзы)", "弟子"),
                new Question( "ученик túdì(туди)", "徒弟"),
                new Question( "любимый ученик àitú(айту)", "爱徒"),
                new Question( "мятежный ученик nìtú(ниту)", "逆徒"),
                new Question( "грешный ученик niètú(нету)", "孽徒"),
                new Question( "Ваша милость géxià(гэся)", "阁下"),
                new Question( "Вы (книжн.) zúxià(цзуся)", "足下"),
                new Question( "я (скромно) zàixià(цзайся)", "在下"),
                new Question( "я (скромно) bǐrén(бирэнь)", "鄙人"),
                new Question( "я (высокомерно) běnzuò(бэньцзо)", "本座"),


               };
               questions25 = new List<Question>
               {
                  // ===== ЧУВСТВА =====
                new Question( "любовь àiqíng(айцин)", "爱情"),
                new Question( "чувства gǎnqíng(ганьцин)", "感情"),
                new Question( "родственные чувства qīnqíng(циньцин)", "亲情"),
                new Question( "дружба yǒuqíng(юцин)", "友情"),
                new Question( "слепая любовь chīqíng(чицин)", "痴情"),
                new Question( "одержимое сердце chīxīn(чисинь)", "痴心"),
                new Question( "навязчивая идея zhíniàn(чжинянь)", "执念"),
                new Question( "тосковать sīniàn(сынянь)", "思念"),
                new Question( "скучать xiǎngniàn(сяннянь)", "想念"),
                new Question( "вспоминать с тоской huáiniàn(хуайнянь)", "怀念"),
                new Question( "привязанность juànliàn(цзюаньлянь)", "眷恋"),
                new Question( "не хотеть расставаться liúliàn(люлянь)", "留恋"),
                new Question( "обожать àimù(айму)", "爱慕"),
                new Question( "тайная любовь ànliàn(аньлянь)", "暗恋"),
                new Question( "признаться в любви biǎobái(бяобай)", "表白"),
                new Question( "сердце дрогнуло xīndòng(синьдун)", "心动"),
                new Question( "сердцебиение xīntiào(синьтяо)", "心跳"),
                new Question( "болеть сердцем xīnténg(синьтэн)", "心疼"),
                new Question( "разбитое сердце xīn suì(синь суй)", "心碎"),
                new Question( "мягкосердечный xīnruǎn(синьжуань)", "心软"),
                new Question( "жестокосердный xīnhěn(синьхэнь)", "心狠"),
                new Question( "душевная боль xīntòng(синьтун)", "心痛"),
                new Question( "горечь на душе xīnsuān(синьсуань)", "心酸"),
                new Question( "разочарование xīnhán(синьхань)", "心寒"),
                new Question( "сердце умерло xīn sǐ(синь сы)", "心死"),
                new Question( "сердце как мёртвая вода xīn rú sǐshuǐ(синь жу сышуй)", "心如死水"),
                new Question( "все надежды рухнули wàn niàn jù huī(вань нянь цзюй хуэй)", "万念俱灰"),
                new Question( "боль невыносима tòng bù yù shēng(тун бу юй шэн)", "痛不欲生"),
                new Question( "жизнь хуже смерти shēng bù rú sǐ(шэн бу жу сы)", "生不如死"),
                new Question( "сердце разрывается gān cháng cùn duàn(гань чан цунь дуань)", "肝肠寸断"),
                new Question( "разрывающая душу боль sī xīn liè fèi(сы синь ле фэй)", "撕心裂肺"),
                new Question( "врезаться в память kè gǔ míng xīn(кэ гу мин синь)", "刻骨铭心"),
                new Question( "до самой смерти не изменится zhì sǐ bù yú(чжи сы бу юй)", "至死不渝"),
                new Question( "вместе до смерти shēng sǐ xiāng suí(шэн сы сян суй)", "生死相随"),
                new Question( "клятвы в любви hǎi shì shān méng(хай ши шань мэн)", "海誓山盟"),
                new Question( "глубокая привязанность yī wǎng qíng shēn(и ван цин шэнь)", "一往情深"),
                new Question( "любить только одного qíng yǒu dú zhōng(цин ю ду чжун)", "情有独钟"),
                new Question( "«белая луна» (идеал) bái yuèguāng(бай юэгуан)", "白月光"),
                new Question( "«родинка» (незабываемый) zhū shā zhì(чжу ша чжи)", "朱砂痣"),



               };
               questions26 = new List<Question>
               {
                new Question( "император huángdì(хуанди)", "皇帝"),
                new Question( "ругать, обзывать mà(ма)", "骂"),
                new Question( "выругаться, обозвать mà dào(ма дао)", "骂道"),
                new Question( "собака gǒu(гоу)", "狗"),
                new Question( "собачий сын gǒu érzi(гоу эрцзы)", "狗儿子"),
                new Question( "собачий щенок gǒu zǎizi(гоу цзайцзы)", "狗崽子"),
                new Question( "собачья тварь gǒu dōngxi(гоу дунси)", "狗东西"),
                new Question( "сукин сын gǒu niáng yǎng de(гоу нян ян дэ)", "狗娘养的"),
                new Question( "собачья тварь gǒu dōngxi(гоу дунси)", "狗东西"),
                new Question( "молочный щенок nǎi gǒu(най гоу)", "奶狗"),
                new Question( "вырасти в большую собаку zhǎng chéng dà gǒu(чжан чэн да гоу)", "长成大狗"),
                new Question( "старая собака lǎo gǒu(лао гоу)", "老狗"),
                new Question( "сдохнуть gǒu mìng guī tiān(гоу мин гуй тянь)", "狗命归天"),
                new Question( "глупая собака shǎ gǒu(ша гоу)", "傻狗"),
                new Question( "самец собаки, кобель gōnggǒu(гунгоу)", "公狗"),
                new Question( "самый сильный, хуже всего zuì lìhai(цзуй лихай)", "最厉害"),


               };
               questions27 = new List<Question>
               {
                new Question( "конечно dāngrán(данжань)", "当然"),
                new Question( "связанный, относящийся xiāngguān(сянгуань)", "相关"),
                new Question( "описание, образ xíngróng(синжун)", "形容"),
                new Question( "не слишком плохо bù suàn tài chà(бу суань тай ча)", "不算太差"),
                new Question( "например bǐrú(бижу)", "比如"),
                new Question( "мимолётная любовная связь lùshuǐ qíngyuán(лушуй цинъюань)", "露水情缘"),
                new Question( "притворный гнев yáng nù(ян ну)", "佯怒"),
                new Question( "кровать, ложе tà(та)", "榻"),
                

               };
               questions28 = new List<Question>
               {
                new Question( "сладкие речи tián yán(тянь янь)", "甜言"),
                new Question( "душа, дух húnpò(хуньпо)", "魂魄"),
                new Question( "смертоносное оружие xiōngqì(сюнци)", "凶器"),
                new Question( "жизнь, жизнь любимой qīngqīng xìngmìng(цинцин синмин)", "卿卿性命"),
                new Question( "хвастаться, выставлять напоказ xuànyào(сюаньяо)", "炫耀"),
                new Question( "все знают rén rén jiē zhī(жэнь жэнь цзе чжи)", "人人皆知"),
                new Question( "красивый, статный rén jùn(жэнь цзюнь)", "人俊"),
                new Question( "мощный, сильный qì měng(ци мэн)", "器猛"),

               };
               questions29 = new List<Question>
               {
                new Question( "пресытиться, насытиться tāo zú yì mǎn(тао цзу и мань)", "饕足意满"),
                new Question( "сильное волнение, влечение xīn chí shén yáo(синь чи шэнь яо)", "心弛神摇"),
                new Question( "нельзя не сказать bùdébù shuō(будэбу шо)", "不得不说"),
                new Question( "действительно, точно quèshí(цюэши)", "确实"),
                new Question( "вилять хвостом, угодничать yáo tóu bǎi wěi(яо тоу бай вэй)", "摇头摆尾"),
                



               };
               questions30 = new List<Question>
               {

                new Question( "вплоть до, пока не zhídào(чжидао)", "直到"),
                new Question( "культивация xiūzhēn(сючжэнь)", "修真"),
                new Question( "внезапно, резко zhòurán(чжоужань)", "骤然"),
                new Question( "исчезнуть, рассеяться xiāosàn(сяосань)", "消散"),
                new Question( "однажды yǒu yī tiān(ю и тянь)", "有一天"),
                new Question( "далёкая окраина yuǎn jiāng(юань цзян)", "远疆"),
                new Question( "маленькая школа сяньмэнь(сяньмэнь)", "仙门"),
               


               };
               questions31 = new List<Question>
               {
                new Question( "серо-белый huī bái(хуэй бай)", "灰白"),
                new Question( "немного похож на волка yǒudiǎn xiàng láng(юдянь сян лан)", "有点像狼"),
                new Question( "размером с дыню guā nàme dà(гуа намэ да)", "瓜那么大"),
                new Question( "глуповатый, дынеголовый guā tóu guā nǎo(гуа тоу гуа нао)", "瓜头瓜脑"),
                new Question( "круглый и толстый, как шарик gǔn pàng hún yuán(гунь пан хунь юань)", "滚胖浑圆"),

               };
               questions33 = new List<Question>
               {
                new Question( "но при этом ещё piān hái(пянь хай)", "偏还"),
                new Question( "грозный, величественный wēifēng(вэйфэн)", "威风"),
                new Question( "носиться как бешеный по всему залу mǎn dàdiàn fēng pǎo(мань дядянь фэн пао)", "满大殿疯跑"),
                new Question( "вдруг, внезапно hūrán(хурань)", "忽然"),
                new Question( "тихо, низким голосом dīshēng(дишэн)", "低声"),
                
                

               };
               questions34 = new List<Question>
               {
                new Question( "оба глаза shuāng mù(шуан му)", "双目"),
                new Question( "плотно закрыть hé shí(хэ ши)", "阖实"),
                new Question( "снова, опять fù yòu(фу ю)", "复又"),
                new Question( "жизнь rén shēng(жэнь шэн)", "人生"),
                new Question( "милость и позор chǒng rǔ(чун жу)", "宠辱"),
                new Question( "падения и взлёты diē dàng(де дан)", "跌宕"),
                new Question( "то вверх, то вниз huò qǐ huò fú(хо ци хо фу)", "或起或伏"),
               

               };
               questions35 = new List<Question>
               {
                new Question( "всё перепробовал, всё надоело wán nì le(вань ни лэ)", "玩腻了"),
                new Question( "скучно, пресно fáwèi(фавэй)", "乏味"),
                new Question( "одинокий gūdān(гундань)", "孤单"),
                new Question( "знакомые люди shúxī de rén(шуси дэ жэнь)", "熟悉的人"),
                new Question( "всё меньше yuè lái yuè shǎo(юэ лай юэ шао)", "越来越少"),
                new Question( "даже lián(лянь)", "连"),
          

               };
               questions36 = new List<Question>
               {
                new Question( "почти, примерно chàbuduō(чабу-до)", "差不多"),
                new Question( "пора заканчивать gāi jiéshù le(гай цзешу лэ)", "该结束了"),
                new Question( "фруктовая ваза guǒpán(гопань)", "果盘"),
                new Question( "отщипнуть, сорвать qiā xià(ця ся)", "掐下"),
                new Question( "сверкающий, прозрачный jīngyíng(цзинъин)", "晶莹"),
                new Question( "полный, сочный fēngrùn(фэнжунь)", "丰润"),
                new Question( "виноград pútao(путао)", "葡萄"),
                new Question( "медленно-неторопливо mànyōuyōu(мань-ю-ю)", "慢悠悠"),
                new Question( "содрать, очистить bō qù(бо цюй)", "剥去"),
                new Question( "фиолетовая кожура zǐpí(цзыпи)", "紫皮"),

               };
               questions37 = new List<Question>
               {
                new Question( "неторопливо, с достоинством cóngróng(цунжун)", "从容"),
                new Question( "искусно, мастерски xiánshú(сяньшу)", "娴熟"),
                new Question( "в шатре zhàng zhōng(чжан чжун)", "帐中"),
                new Question( "одежда, платье yīshān(ишань)", "衣衫"),
                new Question( "интерес угас, пресыщение yì xìng lán shān(и син лань шань)", "意兴阑珊"),
                new Question( "лень lǎn(лань)", "懒"),


               };
            questions38 = new List<Question>
               {
                // ===== ВРЕМЕНА СУТОК (12 часов) =====
                new Question( "время Крысы (23:00-01:00) zǐ shí(цзы ши)",  "子时"),
                new Question( "время Быка (01:00-03:00) chǒu shí(чоу ши)",  "丑时"),
                new Question( "время Тигра (03:00-05:00) yín shí(инь ши)",  "寅时" ),
                new Question( "время Кролика (05:00-07:00) mǎo shí(мао ши)",  "卯时"),
                new Question( "время Дракона (07:00-09:00) chén shí(чэнь ши)",  "辰时"),
                new Question( "время Змеи (09:00-11:00) sì shí(сы ши)",  "巳时"),
                new Question( "время Лошади (11:00-13:00) wǔ shí(у ши)", "午时"),
                new Question( "время Овцы (13:00-15:00) wèi shí(вэй ши)", "未时"),
                new Question( "время Обезьяны (15:00-17:00) shēn shí(шэнь ши)","申时"),
                new Question( "время Петуха (17:00-19:00) yǒu shí(ю ши)", "酉时"),
                new Question( "время Собаки (19:00-21:00) xū shí(сюй ши)",  "戌时"),
                new Question( "время Свиньи (21:00-23:00) hài shí(хай ши)",  "亥时"),

                // ===== СЕЗОНЫ =====
                new Question( "весна chūn(чунь)",  "春"),
                new Question( "лето xià(ся)",  "夏"),
                new Question( "осень qiū(цю)", "秋"),
                new Question( "зима dōng(дун)",  "冬"),
                new Question( "зимнее здоровье (сезонный уход) dōng jì yǎng shēng(дун цзи ян шэн)",  "冬季养生"),

                // ===== ДАТЫ, ДНИ, МЕСЯЦЫ =====
                new Question( "понедельник xīng qī yī(син ци и)",  "星期一"),
                new Question( "шестой день месяца (лунного) chū liù(чу лю)",  "初六"),
                new Question( "одиннадцатый месяц shí yī yuè(ши и юэ)",  "十一月"),
                new Question( "большой месяц (30 дней) dà yuè(да юэ)",  "大月"),
                new Question( "год лошади bǐng wǔ(бин у)",  "丙午"),

                // ===== ТРАДИЦИОННЫЕ ПОНЯТИЯ КАЛЕНДАРЯ =====
                new Question( "благоприятно, хорошо для... yí(и)",  "宜"),
                new Question( "неблагоприятно, избегать jì(цзи)",  "忌"),
                new Question( "благоприятный час (время удачи) jí shí(цзи ши)", "吉时"),
                new Question( "знак зодиака (Стрелец и т.д.) zuò(цзо)","座"),
                new Question( "гороскоп на день (8 иероглифов) bā zì(ба цзы)", "八字"),
                new Question( "календарь, альманах huáng lì(хуан ли)",  "黄历" ),

                // ===== ВРЕМЕННЫЕ ОТРЕЗКИ И ПРИРОДА =====
                new Question( "рассвет, начало дня (03:00-05:00) líng chén(лин чэнь)",  "凌晨"),
                new Question( "сумерки, вечер (перед закатом) huáng hūn(хуан хунь)",  "黄昏"),
                new Question( "полночь bàn yè(бань е)",  "半夜"),
                new Question( "солнцестояние (зимнее) dōng zhì(дун чжи)",  "冬至"),
                // ===== 24 СЕЗОНА (ВЕСНА) =====
                new Question( "начало весны lì chūn(ли чунь)", "立春"),
                new Question( "дождевая вода yǔ shuǐ(юй шуй)",  "雨水"),
                new Question( "пробуждение насекомых jīng zhé(цзин чжэ)",  "惊蛰"),
                new Question( "весеннее равноденствие chūn fēn(чунь фэнь)",  "春分"),
                new Question( "ясность и чистота qīng míng(цин мин)", "清明"),
                new Question( "хлебные дожди gǔ yǔ(гу юй)",  "谷雨"),

                // ===== 24 СЕЗОНА (ЛЕТО) =====
                new Question( "начало лета lì xià(ли ся)",   "立夏"),
                new Question( "малое изобилие xiǎo mǎn(сяо мань)",   "小满"),
                new Question( "колошение хлебов máng zhòng(ман чжун)",   "芒种"),
                new Question( "летнее солнцестояние xià zhì(ся чжи)",    "夏至" ),
                new Question( "малая жара xiǎo shǔ(сяо шу)",   "小暑"),
                new Question( "большая жара dà shǔ(да шу)",   "大暑"),

                // ===== 24 СЕЗОНА (ОСЕНЬ) =====
                new Question( "начало осени lì qiū(ли цю)",   "立秋"),
                new Question( "конец жары chǔ shǔ(чу шу)",    "处暑"),
                new Question( "белая роса bái lù(бай лу)",    "白露"),
                new Question( "осеннее равноденствие qiū fēn(цю фэнь)",    "秋分" ),
                new Question( "холодная роса hán lù(хань лу)",   "寒露"),
                new Question( "выпадение инея shuāng jiàng(шуан цзян)",    "霜降"),

                // ===== 24 СЕЗОНА (ЗИМА) =====
                new Question( "начало зимы lì dōng(ли дун)",   "立冬"),
                new Question( "малые снега xiǎo xuě(сяо сюэ)",    "小雪"),
                new Question( "большие снега dà xuě(да сюэ)",    "大雪"),
                new Question( "зимнее солнцестояние dōng zhì(дун чжи)",    "冬至" ),
                new Question( "малая стужа xiǎo hán(сяо хань)",   "小寒"),
                new Question( "большая стужа dà hán(да хань)",    "大寒"),

                // ===== ПРАЗДНИКИ =====
                new Question( "Праздник весны (Китайский Новый год) Chūn jié(чунь цзе)",   "春节"),
                new Question( "Праздник фонарей Yuán xiāo jié(юань сяо цзе)",   "元宵节"),
                new Question( "День поминовения усопших Qīng míng jié(цин мин цзе)",    "清明节"),
                new Question( "Праздник драконьих лодок Duān wǔ jié(дуань у цзе)",   "端午节" ),
                new Question( "Праздник влюбленных Qī xī jié(ци си цзе)",   "七夕节"),
                new Question( "Праздник середины осени Zhōng qiū jié(чжун цю цзе)",    "中秋节"),
                new Question( "Праздник двойной девятки Chóng yáng jié(чун ян цзе)",    "重阳节"),
                new Question( "Канун Нового года Chú xī(чу си)",    "除夕" ),
                new Question( "Национальный день Китая Guó qìng jié(го цин цзе)",   "国庆节"),

                new Question( "противостоять, конфликт (с зодиаком) chōng(чун)", "冲"),
                new Question( "злая сила, негативное направление shà(ша)", "煞"),
                new Question( "дух плода (защитник беременности) tāi shén(тай шэнь)", "胎神"),
                new Question( "час удачи, время помощи (букв. час благородного человека) guì rén shí(гуй жэнь ши)", "贵人时"),


               };

            questions39 = new List<Question>
               {
               
// ===== МЕСТНЫЕ РОССИЙСКИЕ (исконные для северных широт) =====
				new Question( "картофель tǔ dòu(ту доу)", "土豆"),
                new Question( "свёкла tián cài(тянь цай)", "甜菜"),
                new Question( "репа wú jīng(у цзин)", "芜菁"),
                new Question( "редька luó bo(ло бо)", "萝卜"),
                new Question( "капуста bái cài(бай цай)", "白菜"),
                new Question( "лук репчатый cōng tóu(цун тоу)", "葱头"),
                new Question( "чеснок dà suàn(да суань)", "大蒜"),
                new Question( "морковь hú luó bo(ху ло бо)", "胡萝卜"),
                new Question( "тыква nán guā(нань гуа)", "南瓜"),
                new Question( "пастернак bái luó bo(бай ло бо)", "白萝卜"),
                new Question( "хрен là gēn(ла гэнь)", "辣根"),
                new Question( "щавель suān mó(суань мо)", "酸模"),

// ===== МИРОВЫЕ / ЗАВЕЗЁННЫЕ =====
				new Question( "кукуруза yù mǐ(юй ми)", "玉米"),
                new Question( "огурец huáng guā(хуан гуа)", "黄瓜"),
                new Question( "помидор xī hóng shì(си хун ши)", "西红柿"),
                new Question( "гриб mó gu(мо гу)", "蘑菇"),
                new Question( "баклажан qié zi(це цзы)", "茄子"),
                new Question( "перец сладкий tián jiāo(тянь цзяо)", "甜椒"),
                new Question( "перец чили là jiāo(ла цзяо)", "辣椒"),
                new Question( "кабачок xī hú lu(си ху лу)", "西葫芦"),
                new Question( "фасоль sì jì dòu(сы цзи доу)", "四季豆"),
                new Question( "горох wān dòu(вань доу)", "豌豆"),
                new Question( "брокколи xī lán huā(си лань хуа)", "西兰花"),
                new Question( "цветная капуста cài huā(цай хуа)", "菜花"),

// ===== КИТАЙСКИЕ / АЗИАТСКИЕ =====
				new Question( "бокчой (пекинская капуста) qīng cài(цин цай)", "青菜"),
                new Question( "пак-чой (китайская капуста) xiǎo bái cài(сяо бай цай)", "小白菜"),
                new Question( "китайская брокколи (гайлан) jiè lán(цзе лань)", "芥蓝"),
                new Question( "дайкон (белая редька) bái luó bo(бай ло бо)", "白萝卜"),
                new Question( "ростки сои dòu yá(доу я)", "豆芽"),
                new Question( "ростки маша dòu miáo(доу мяо)", "豆苗"),
                new Question( "китайский лук (порей) jiǔ cài(цзю цай)", "韭菜"),
                new Question( "салат (китайский) shēng cài(шэн цай)", "生菜"),
                new Question( "шпинат bō cài(бо цай)", "菠菜"),
                new Question( "сельдерей qín cài(цинь цай)", "芹菜"),
                new Question( "бамбуковые побеги zhú sǔn(чжу сунь)", "竹笋"),
                new Question( "лотосовый корень lián ǒu(лянь оу)", "莲藕"),
                new Question( "водяной каштан tíng jì(тин цзи)", "荸荠"),
                new Question( "китайская горькая тыква kǔ guā(ку гуа)", "苦瓜"),
                new Question( "зимняя дыня (восковая тыква) dōng guā(дун гуа)", "冬瓜"),
                new Question( "тыква-горлянка hú lu(ху лу)", "葫芦"),
                new Question( "батат (сладкий картофель) hóng shǔ(хун шу)", "红薯"),
                new Question( "таро (японский картофель) yù tou(юй тоу)", "芋头"),
                new Question( "съедобные лилии bǎi hé(бай хэ)", "百合"),
                new Question( "древесные грибы (муэр) mù ěr(му эр)", "木耳"),
                new Question( "грибы шиитаке xiāng gū(сян гу)", "香菇"),
                new Question( "энооки jīn zhēn gū(цзинь чжэнь гу)", "金针菇"),
                new Question( "белый древесный гриб yín ěr(инь эр)", "银耳"),

               };
            questions40 = new List<Question>
            {
                // ===== ФРУКТЫ (местные / северные) =====
				new Question( "яблоко píng guǒ(пин го)", "苹果"),
                new Question( "груша lí(ли)", "梨"),
                new Question( "слива lǐ zi(ли цзы)", "李子"),
                new Question( "вишня yīng táo(ин тао)", "樱桃"),
                new Question( "абрикос xìng(син)", "杏"),
                new Question( "персик táo(тао)", "桃"),
                new Question( "клубника cǎo méi(цао мэй)", "草莓"),
                new Question( "малина fù pén zi(фу пэнь цзы)", "覆盆子"),
                new Question( "смородина hēi jiā lún(хэй цзя лунь)", "黑加仑"),
                new Question( "крыжовник cù lì(цу ли)", "醋栗"),

// ===== ФРУКТЫ (тропические / мировые) =====
				new Question( "банан xiāng jiāo(сян цзяо)", "香蕉"),
                new Question( "апельсин chéng zi(чэн цзы)", "橙子"),
                new Question( "мандарин jú zi(цзюй цзы)", "橘子"),
                new Question( "лимон níng méng(нин мэн)", "柠檬"),
                new Question( "лайм qīng níng(цин нин)", "青柠"),
                new Question( "грейпфрут xī yòu(си ю)", "西柚"),
                new Question( "виноград pú tao(пу тао)", "葡萄"),
                new Question( "арбуз xī guā(си гуа)", "西瓜"),
                new Question( "дыня tián guā(тянь гуа)", "甜瓜"),
                new Question( "ананас bō luó(бо ло)", "菠萝"),
                new Question( "манго máng guǒ(ман го)", "芒果"),
                new Question( "папайя mù guā(му гуа)", "木瓜"),
                new Question( "киви mí hóu táo(ми хоу тао)", "猕猴桃"),
                new Question( "гранат shí liu(ши лю)", "石榴"),
                new Question( "хурма shì zi(ши цзы)", "柿子"),
                new Question( "инжир wú huā guǒ(у хуа го)", "无花果"),
                new Question( "авокадо è lí(э ли)", "鳄梨"),
                new Question( "кокос yē zi(е цзы)", "椰子"),

// ===== ФРУКТЫ (китайские / азиатские) =====
				new Question( "личи lì zhī(ли чжи)", "荔枝"),
                new Question( "лонган lóng yǎn(лун янь)", "龙眼"),
                new Question( "рамбутан hóng máo dān(хун мао дань)", "红毛丹"),
                new Question( "дуриан liú lián(лю лянь)", "榴莲"),
                new Question( "мушмула (локва) pí pá(пи па)", "枇杷"),
                new Question( "ююба (китайский финик) zǎo(цзао)", "枣"),
                new Question( "помело yòu zi(ю цзы)", "柚子"),
                new Question( "кумкват jīn jú(цзинь цзюй)", "金橘"),
                new Question( "мангостин shān zhú(шань чжу)", "山竹"),
                new Question( "питайя (драконий фрукт) huǒ lóng guǒ(хо лун го)", "火龙果"),

// ===== ЯГОДЫ =====
				new Question( "черника lán méi(лань мэй)", "蓝莓"),
                new Question( "голубика dù juān huā(ду цзюань хуа)", "杜鹃花"),
                new Question( "ежевика hēi méi(хэй мэй)", "黑莓"),
                new Question( "малина fù pén zi(фу пэнь цзы)", "覆盆子"),
                new Question( "земляника (клубника) cǎo méi(цао мэй)", "草莓"),
                new Question( "брусника hóng dòu yuè jú(хун доу юэ цзюй)", "红豆越橘"),
                new Question( "клюква màn yuè jú(мань юэ цзюй)", "蔓越橘"),
                new Question( "смородина hēi jiā lún(хэй цзя лунь)", "黑加仑"),
                new Question( "крыжовник cù lì(цу ли)", "醋栗"),
                new Question( "облепиха shā jí(ша цзи)", "沙棘"),
                new Question( "рябина shān zhā(шань чжа)", "山楂"),
                new Question( "шиповник méi guī guǒ(мэй гуй го)", "玫瑰果"),
                new Question( "виноград pú tao(пу тао)", "葡萄"),
                new Question( "арбуз xī guā(си гуа)", "西瓜"),
                new Question( "дыня tián guā(тянь гуа)", "甜瓜"),


            }; questions41 = new List<Question>
            {
                // ===== ЗЕЛЕНЬ =====
				new Question( "зелёный лук cōng(цун)", "葱"),
                new Question( "укроп shí luó(ши ло)", "莳萝"),
                new Question( "петрушка xiāng cài(сян цай)", "香菜"),
                new Question( "кинза (кориандр) xiāng cài(сян цай)", "香菜"),
                new Question( "мята bò he(бо хэ)", "薄荷"),
                new Question( "базилик luó lè(ло лэ)", "罗勒"),
                new Question( "розмарин mí dié xiāng(ми де сян)", "迷迭香"),
                new Question( "тимьян bǎi lǐ xiāng(бай ли сян)", "百里香"),
                new Question( "шалфей shǔ wěi cǎo(шу вэй цао)", "鼠尾草"),
                new Question( "тархун yīn chén(инь чэнь)", "茵陈"),
                new Question( "зелёный лук-порей jiǔ cài(цзю цай)", "韭菜"),
                new Question( "лук-шалот xiǎo cōng(сяо цун)", "小葱"),
                new Question( "сельдерей qín cài(цинь цай)", "芹菜"),

// ===== СПЕЦИИ (базовые) =====
				new Question( "соль shí yán(ши янь)", "食盐"),
                new Question( "сахар bái táng(бай тан)", "白糖"),
                new Question( "чёрный перец hēi hú jiāo(хэй ху цзяо)", "黑胡椒"),
                new Question( "белый перец bái hú jiāo(бай ху цзяо)", "白胡椒"),
                new Question( "сычуаньский перец huā jiāo(хуа цзяо)", "花椒"),
                new Question( "бадьян bā jiǎo(ба цзяо)", "八角"),
                new Question( "корица guì pí(гуй пи)", "桂皮"),
                new Question( "гвоздика dīng xiāng(дин сян)", "丁香"),
                new Question( "лавровый лист xiāng yè(сян е)", "香叶"),
                new Question( "куркума jiāng huáng(цзян хуан)", "姜黄"),
                new Question( "имбирь shēng jiāng(шэн цзян)", "生姜"),
                new Question( "чеснок dà suàn(да суань)", "大蒜"),
                new Question( "ваниль xiāng cǎo(сян цао)", "香草"),
                new Question( "кардамон dòu kòu(доу коу)", "豆蔻"),
                new Question( "мускатный орех ròu dòu kòu(жоу доу коу)", "肉豆蔻"),
                new Question( "паприка tián hóng jiāo fěn(тянь хун цзяо фэнь)", "甜红椒粉"),
                new Question( "чили-порошок là jiāo fěn(ла цзяо фэнь)", "辣椒粉"),
                new Question( "зира (кумин) zī rán(цзы жань)", "孜然"),
                new Question( "горчица jiè mò(цзе мо)", "芥末"),
                new Question( "уксус cù(цу)", "醋"),
                new Question( "соевый соус jiàng yóu(цзян ю)", "酱油"),


            }; questions42 = new List<Question>
            {

                // ===== ОРЕХИ И СЕМЕЧКИ =====
				new Question( "грецкий орех hé tao(хэ тао)", "核桃"),
                new Question( "миндаль xìng rén(син жэнь)", "杏仁"),
                new Question( "арахис huā shēng(хуа шэн)", "花生"),
                new Question( "кешью yāo guǒ(яо го)", "腰果"),
                new Question( "фисташки kāi xīn guǒ(кай синь го)", "开心果"),
                new Question( "фундук zhēn zi(чжэнь цзы)", "榛子"),
                new Question( "кедровый орех sōng zǐ(сун цзы)", "松子"),
                new Question( "семечки подсолнуха guā zǐ(гуа цзы)", "瓜子"),
                new Question( "тыквенные семечки nán guā zǐ(нань гуа цзы)", "南瓜子"),
                new Question( "семена лотоса lián zǐ(лянь цзы)", "莲子"),
                new Question( "семена чиа qí yà zǐ(ци я цзы)", "奇亚籽"),
                new Question( "кунжут zhī ma(чжи ма)", "芝麻"),

// ===== СУХОФРУКТЫ =====
				new Question( "изюм pú tao gān(пу тао гань)", "葡萄干"),
                new Question( "чернослив xī méi gān(си мэй гань)", "西梅干"),
                new Question( "курага xìng gān(син гань)", "杏干"),
                new Question( "сушёные финики zǎo gān(цзао гань)", "枣干"),
                new Question( "сушёные яблоки píng guǒ gān(пин го гань)", "苹果干"),
                new Question( "сушёная груша lí gān(ли гань)", "梨干"),
                new Question( "сушёная хурма shì bǐng(ши бин)", "柿饼"),
                new Question( "сушёные бананы xiāng jiāo gān(сян цзяо гань)", "香蕉干"),
                new Question( "сушёное манго máng guǒ gān(ман го гань)", "芒果干"),
                new Question( "сушёная клюква màn yuè jú gān(мань юэ цзюй гань)", "蔓越橘干"),
                new Question( "сушёная вишня yīng táo gān(ин тао гань)", "樱桃干"),
                new Question( "сушёный инжир wú huā guǒ gān(у хуа го гань)", "无花果干"),
                new Question( "сушёные персики táo gān(тао гань)", "桃干"),
                new Question( "сушёные абрикосы xìng rén(син жэнь)", "杏仁"),


            }; questions43 = new List<Question>
            {

                // ===== БОБОВЫЕ =====
				new Question( "фасоль dòu(доу)", "豆"),
                new Question( "соя dà dòu(да доу)", "大豆"),
                new Question( "чечевица biǎn dòu(бянь доу)", "扁豆"),
                new Question( "горох wān dòu(вань доу)", "豌豆"),
                new Question( "нут (турецкий горох) yīng zuǐ dòu(ин цзуй доу)", "鹰嘴豆"),
                new Question( "красная фасоль hóng dòu(хун доу)", "红豆"),
                new Question( "чёрная фасоль hēi dòu(хэй доу)", "黑豆"),
                new Question( "маш (бобы мунг) lǜ dòu(люй доу)", "绿豆"),
                new Question( "белая фасоль bái dòu(бай доу)", "白豆"),
                new Question( "фасоль адзуки hóng dòu(хун доу)", "红豆"),
                new Question( "конские бобы cán dòu(цань доу)", "蚕豆"),
                new Question( "арахис huā shēng(хуа шэн)", "花生"),

// ===== КРУПЫ =====
				new Question( "рис mǐ(ми)", "米"),
                new Question( "рис (варёный) mǐ fàn(ми фань)", "米饭"),
                new Question( "рис (клейкий) nuò mǐ(но ми)", "糯米"),
                new Question( "рис (длиннозёрный) xiān mǐ(сянь ми)", "籼米"),
                new Question( "рис (круглозёрный) jīng mǐ(цзин ми)", "粳米"),
                new Question( "пшено xiǎo mǐ(сяо ми)", "小米"),
                new Question( "пшеница xiǎo mài(сяо май)", "小麦"),
                new Question( "овёс yàn mài(янь май)", "燕麦"),
                new Question( "ячмень dà mài(да май)", "大麦"),
                new Question( "гречка qiáo mài(цяо май)", "荞麦"),
                new Question( "кукуруза yù mǐ(юй ми)", "玉米"),
                new Question( "просо huáng mǐ(хуан ми)", "黄米"),
                new Question( "сорго gāo liang(гао лян)", "高粱"),
                new Question( "киноа lí mài(ли май)", "藜麦"),

            }; questions44 = new List<Question>
            {

                // ===== МУКА =====
				new Question( "мука (пшеничная) miàn fěn(мянь фэнь)", "面粉"),
                new Question( "мука (рисовая) mǐ fěn(ми фэнь)", "米粉"),
                new Question( "мука (кукурузная) yù mǐ fěn(юй ми фэнь)", "玉米粉"),
                new Question( "мука (гречневая) qiáo mài fěn(цяо май фэнь)", "荞麦粉"),
                new Question( "мука (овсяная) yàn mài fěn(янь май фэнь)", "燕麦粉"),
                new Question( "мука (клейкая) nuò mǐ fěn(но ми фэнь)", "糯米粉"),
                new Question( "мука (пшеничная высший сорт) jīng zhì miàn fěn(цзин чжи мянь фэнь)", "精致面粉"),
                new Question( "отруби fū pí(фу пи)", "麸皮"),
                new Question( "крахмал diàn fěn(дянь фэнь)", "淀粉"),

// ===== ДРОЖЖИ И РАЗРЫХЛИТЕЛИ =====
				new Question( "дрожжи jiào mǔ(цзяо му)", "酵母"),
                new Question( "сухие дрожжи gān jiào mǔ(гань цзяо му)", "干酵母"),
                new Question( "свежие дрожжи xiān jiào mǔ(сянь цзяо му)", "鲜酵母"),
                new Question( "пищевая сода xiǎo sū dǎ(сяо су да)", "小苏打"),
                new Question( "разрыхлитель pào dǎ fěn(пао да фэнь)", "泡打粉"),
                new Question( "закваска (старое тесто) lǎo miàn(лао мянь)", "老面"),
                new Question( "дрожжевое тесто fā miàn(фа мянь)", "发面"),
                // ===== ВИДЫ ТЕСТА =====
				new Question( "тесто (общее) miàn tuán(мянь туань)", "面团"),
                new Question( "пресное тесто (без дрожжей) sǐ miàn(сы мянь)", "死面"),
                new Question( "дрожжевое тесто fā miàn(фа мянь)", "发面"),
                new Question( "слоёное тесто sū pí(су пи)", "酥皮"),
                new Question( "пельменное тесто jiǎo zi pí(цзяо цзы пи)", "饺子皮"),
                new Question( "тесто для лапши miàn tiáo(мянь тяо)", "面条"),
                new Question( "тесто для паровых булочек bāo zi pí(бао цзы пи)", "包子皮"),
                new Question( "тесто для блинчиков bǐng pí(бин пи)", "饼皮"),
                new Question( "тесто для вонтонов hún tun pí(хунь тунь пи)", "馄饨皮"),
                new Question( "рисовое тесто mǐ jiāng(ми цзян)", "米浆"),
                new Question( "кукурузное тесто yù mǐ miàn(юй ми мянь)", "玉米面"),
                new Question( "гречневое тесто qiáo mài miàn(цяо май мянь)", "荞麦面"),
                new Question( "овсяное тесто yàn mài miàn(янь май мянь)", "燕麦面"),
                new Question( "пшеничное тесто miàn fěn(мянь фэнь)", "面粉"),
                new Question( "заварное тесто tāng miàn(тан мянь)", "汤面"),
                new Question( "сдобное тесто tián miàn tuán(тянь мянь туань)", "甜面团"),
                new Question( "тесто для пиццы pī sà bǐng pí(пи са бин пи)", "披萨饼皮"),
                new Question( "тесто для хлеба miàn bāo tuán(мянь бао туань)", "面包团"),


            }; questions45 = new List<Question>
            {

                // ===== СОУСЫ =====
				new Question( "соевый соус jiàng yóu(цзян ю)", "酱油"),
                new Question( "устричный соус háo yóu(хао ю)", "蚝油"),
                new Question( "рыбный соус yú lù(юй лу)", "鱼露"),
                new Question( "уксус cù(цу)", "醋"),
                new Question( "рисовый уксус mǐ cù(ми цу)", "米醋"),
                new Question( "чёрный уксус chén cù(чэнь цу)", "陈醋"),
                new Question( "соус чили là jiāo jiàng(ла цзяо цзян)", "辣椒酱"),
                new Question( "паста из чили (doubanjiang) dòu bàn jiàng(доу бань цзян)", "豆瓣酱"),
                new Question( "кунжутная паста zhī ma jiàng(чжи ма цзян)", "芝麻酱"),
                new Question( "арахисовая паста huā shēng jiàng(хуа шэн цзян)", "花生酱"),
                new Question( "томатная паста xī hóng shì jiàng(си хун ши цзян)", "西红柿酱"),
                new Question( "устричный соус háo yóu(хао ю)", "蚝油"),
                new Question( "сладкий соус (из сои) tián miàn jiàng(тянь мянь цзян)", "甜面酱"),
                new Question( "уксус с чили là cù(ла цу)", "辣醋"),
                new Question( "соус хойсин hǎi xiān jiàng(хай сянь цзян)", "海鲜酱"),
                new Question( "майонез dàn huáng jiàng(дань хуан цзян)", "蛋黄酱"),
                new Question( "горчица jiè mò(цзе мо)", "芥末"),
                new Question( "мед fēng mì(фэн ми)", "蜂蜜"),

            }; questions46 = new List<Question>
            {
                // ===== МЯСО (общие категории) =====
				new Question( "мясо ròu(жоу)", "肉"),
                new Question( "говядина niú ròu(ню жоу)", "牛肉"),
                new Question( "свинина zhū ròu(чжу жоу)", "猪肉"),
                new Question( "курица (мясо) jī ròu(цзи жоу)", "鸡肉"),
                new Question( "баранина yáng ròu(ян жоу)", "羊肉"),
                new Question( "утка (мясо) yā ròu(я жоу)", "鸭肉"),
                new Question( "рыба yú(юй)", "鱼"),
                new Question( "индейка huǒ jī(хо цзи)", "火鸡"),
                new Question( "кролик tù ròu(ту жоу)", "兔肉"),
                new Question( "оленина lù ròu(лу жоу)", "鹿肉"),
                new Question( "телятина xiǎo niú ròu(сяо ню жоу)", "小牛肉"),

// ===== МЯСНЫЕ ЧАСТИ И СУБПРОДУКТЫ =====
				new Question( "грудинка xiōng ròu(сюн жоу)", "胸肉"),
                new Question( "окорок tuǐ ròu(туй жоу)", "腿肉"),
                new Question( "лопатка jiān ròu(цзянь жоу)", "肩肉"),
                new Question( "вырезка lǐ jǐ ròu(ли цзи жоу)", "里脊肉"),
                new Question( "печень gān(гань)", "肝"),
                new Question( "сердце xīn(синь)", "心"),
                new Question( "почка shèn(шэнь)", "肾"),
                new Question( "желудок wèi(вэй)", "胃"),
                new Question( "язык shé(шэ)", "舌"),
                new Question( "мозг nǎo(нао)", "脑"),
                new Question( "кишки (требуха) cháng(чан)", "肠"),
                new Question( "кожа (шкурка) pí(пи)", "皮"),
                new Question( "кровь xuè(сюэ)", "血"),

// ===== РЫБА И МОРЕПРОДУКТЫ =====
				new Question( "рыба yú(юй)", "鱼"),
                new Question( "морской окунь lú yú(лу юй)", "鲈鱼"),
                new Question( "карп lǐ yú(ли юй)", "鲤鱼"),
                new Question( "карась jì yú(цзи юй)", "鲫鱼"),
                new Question( "лосось sān wén yú(сань вэнь юй)", "三文鱼"),
                new Question( "тунец jīn qiāng yú(цзинь цян юй)", "金枪鱼"),
                new Question( "треска xuě yú(сюэ юй)", "鳕鱼"),
                new Question( "сельдь qīng yú(цин юй)", "青鱼"),
                new Question( "скумбрия jiāo yú(цзяо юй)", "鲛鱼"),
                new Question( "камбала píng yú(пин юй)", "平鱼"),
                new Question( "угорь shàn yú(шань юй)", "鳝鱼"),
                new Question( "креветка xiā(ся)", "虾"),
                new Question( "краб páng xiè(пан се)", "螃蟹"),
                new Question( "устрица shēng háo(шэн хао)", "生蚝"),
                new Question( "мидия qīng kǒu(цин коу)", "青口"),
                new Question( "гребешок bèi(бэй)", "贝"),
                new Question( "кальмар yóu yú(ю юй)", "鱿鱼"),
                new Question( "осьминог zhāng yú(чжан юй)", "章鱼"),
                new Question( "морской огурец hǎi shēn(хай шэнь)", "海参"),
                new Question( "морское ухо (абалон) bào yú(бао юй)", "鲍鱼"),
                new Question( "морской ёж hǎi dǎn(хай дань)", "海胆"),
                new Question( "медуза hǎi zhé(хай чжэ)", "海蜇"),
                new Question( "икра yú zǐ(юй цзы)", "鱼籽"),


            }; questions47 = new List<Question>
            {

                // ===== МОЛОЧНЫЕ ПРОДУКТЫ =====
				new Question( "молоко niú nǎi(ню най)", "牛奶"),
                new Question( "коровье молоко niú nǎi(ню най)", "牛奶"),
                new Question( "козье молоко shān yáng nǎi(шань ян най)", "山羊奶"),
                new Question( "соевое молоко dòu jiāng(доу цзян)", "豆浆"),
                new Question( "йогурт suān nǎi(суань най)", "酸奶"),
                new Question( "кефир kāi fēi ěr(кай фэй эр)", "开菲尔"),
                new Question( "сметана suān nǎi yóu(суань най ю)", "酸奶油"),
                new Question( "сливки nǎi yóu(най ю)", "奶油"),
                new Question( "масло (сливочное) huáng yóu(хуан ю)", "黄油"),
                new Question( "творог nǎi lào(най лао)", "奶酪"),
                new Question( "сыр nǎi lào(най лао)", "奶酪"),
                new Question( "твёрдый сыр yìng nǎi lào(ин най лао)", "硬奶酪"),
                new Question( "мягкий сыр ruǎn nǎi lào(жуань най лао)", "软奶酪"),
                new Question( "плавленый сыр zài zhì nǎi lào(цзай чжи най лао)", "再制奶酪"),
                new Question( "мороженое (на молоке) nǎi yóu bīng qí lín(най ю бин ци линь)", "奶油冰淇淋"),
                new Question( "сухое молоко tuō zhī nǎi fěn(то чжи най фэнь)", "脱脂奶粉"),
                new Question( "сгущённое молоко liàn rǔ(лянь жу)", "炼乳"),

            }; questions48 = new List<Question>
            {
// ===== СПОСОБЫ ПРИГОТОВЛЕНИЯ (дополнение) =====
				new Question( "варить (в воде) zhǔ(чжу)", "煮"),
                new Question( "жарить (на сковороде) chǎo(чао)", "炒"),
                new Question( "жарить во фритюре zhá(чжа)", "炸"),
                new Question( "жарить на сильном огне bào chǎo(бао чао)", "爆炒"),
                new Question( "тушить (на медленном огне) dùn(дунь)", "炖"),
                new Question( "тушить (в соусе) shāo(шао)", "烧"),
                new Question( "готовить на пару zhēng(чжэн)", "蒸"),
                new Question( "варить (в бульоне) áo(ао)", "熬"),
                new Question( "мариновать yān(янь)", "腌"),
                new Question( "коптить xūn(сюнь)", "熏"),
                new Question( "сушить (в тени) liàng(лян)", "晾"),
                new Question( "замочить (в воде) pào(пао)", "泡"),
                new Question( "бланшировать (обдать кипятком) chāo shuǐ(чао шуй)", "焯水"),
                new Question( "обжаривать до румяной корочки jiān zhì(цзянь чжи)", "煎至"),
                new Question( "переворачивать (при жарке) fān miàn(фань мянь)", "翻面"),
                new Question( "помешивать (быстро) bàn chǎo(бань чао)", "拌炒"),
                new Question( "раскатать (тесто) gǎn(гань)", "擀"),
                new Question( "растянуть (тесто) lā(ла)", "拉"),
                new Question( "слепить (пельмени) bāo(бао)", "包"),
                new Question( "завернуть (в листья) bāo(бао)", "包"),
                new Question( "завязать (мешочек) dǎ jié(да цзе)", "打结"),
                new Question( "охладить lěng què(лэн цюэ)", "冷却"),
                new Question( "подогреть zhòng rè(чжун жэ)", "重热"),
                new Question( "разогреть (в микроволновке) jiā rè(цзя жэ)", "加热"),
                new Question( "снять пену piě qù fú mò(пе цюй фу мо)", "撇去浮沫"),
                new Question( "сцедить (жидкость) lì gān(ли гань)", "沥干"),


            };

            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100001).Checked)
            {
                allquestions.AddRange(questions1);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100002).Checked)
            {
                allquestions.AddRange(questions2);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100003).Checked)
            {
                allquestions.AddRange(questions3);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100004).Checked)
            {
                allquestions.AddRange(questions4);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100005).Checked)
            {
                allquestions.AddRange(questions5);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100006).Checked)
            {
                allquestions.AddRange(questions6);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100007).Checked)
            {
                allquestions.AddRange(questions7);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100008).Checked)
            {
                allquestions.AddRange(questions8);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100009).Checked)
            {
                allquestions.AddRange(questions9);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100010).Checked)
            {
                allquestions.AddRange(questions10);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100011).Checked)
            {
                allquestions.AddRange(questions11);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100012).Checked)
            {
                allquestions.AddRange(questions12);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100013).Checked)
            {
                allquestions.AddRange(questions13);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100014).Checked)
            {
                allquestions.AddRange(questions14);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100015).Checked)
            {
                allquestions.AddRange(questions15);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100016).Checked)
            {
                allquestions.AddRange(questions16);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100017).Checked)
            {
                allquestions.AddRange(questions17);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100018).Checked)
            {
                allquestions.AddRange(questions18);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100019).Checked)
            {
                allquestions.AddRange(questions19);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100020).Checked)
            {
                allquestions.AddRange(questions20);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100021).Checked)
            {
                allquestions.AddRange(questions21);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100022).Checked)
            {
                allquestions.AddRange(questions22);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100023).Checked)
            {
                allquestions.AddRange(questions23);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100024).Checked)
            {
                allquestions.AddRange(questions24);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100025).Checked)
            {
                allquestions.AddRange(questions25);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200001).Checked)
            {
                allquestions.AddRange(questions26);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200002).Checked)
            {
                allquestions.AddRange(questions27);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200003).Checked)
            {
                allquestions.AddRange(questions28);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200004).Checked)
            {
                allquestions.AddRange(questions29);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200005).Checked)
            {
                allquestions.AddRange(questions30);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200006).Checked)
            {
                allquestions.AddRange(questions31);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200007).Checked)
            {
                allquestions.AddRange(questions32);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200008).Checked)
            {
                allquestions.AddRange(questions33);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200009).Checked)
            {
                allquestions.AddRange(questions34);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200010).Checked)
            {
                allquestions.AddRange(questions35);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200011).Checked)
            {
                allquestions.AddRange(questions36);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 200012).Checked)
            {
                allquestions.AddRange(questions37);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100026).Checked)
            {
                allquestions.AddRange(questions38);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100027).Checked)
            {
                allquestions.AddRange(questions39);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100028).Checked)
            {
                allquestions.AddRange(questions40);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100029).Checked)
            {
                allquestions.AddRange(questions41);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100030).Checked)
            {
                allquestions.AddRange(questions42);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100031).Checked)
            {
                allquestions.AddRange(questions43);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100032).Checked)
            {
                allquestions.AddRange(questions44);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100033).Checked)
            {
                allquestions.AddRange(questions45);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100034).Checked)
            {
                allquestions.AddRange(questions46);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100035).Checked)
            {
                allquestions.AddRange(questions47);
            }
            if (_mainForm.FindNodeByTag(_mainForm.treeView1.Nodes, 100036).Checked)
            {
                allquestions.AddRange(questions48);
            }

            questions = new List<Question>(allquestions);
        }
        private void DisplayQuestion()
        {
            if (currentQuestionIndex < questions.Count)
            {
                Question q = questions[currentQuestionIndex];
                lblQuestion.Text = $"Вопрос {currentQuestionIndex + 1}/{questions.Count}: \n{q.Text}";
                Random rand = new Random();
                List<string> AllAnswers = allquestions.Select(p => p.Answer).Where(answer => answer != q.Answer).ToList();
                
                for (int i = 0; i < buttons.Length; i++)
                {
                    if (i == 0)
                        buttons[i].Text = q.Answer;
                    else
                        buttons[i].Text = AllAnswers[rand.Next(AllAnswers.Count)];
                   
                }
                
                int n = buttons.Length;
                while (n > 1)
                {
                    n--;
                    int k = rand.Next(n + 1);
                    string temp = buttons[k].Text;
                    buttons[k].Text = buttons[n].Text;
                    buttons[n].Text = temp;
                }
               
            }
        }

        


        private void DisplayColors()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                
                if (buttons[i].Text == questions[currentQuestionIndex].Answer)
                {
                    
                    buttons[i].BackColor = Color.LightGreen;
                }
                else
                    buttons[i].BackColor = Color.Coral;
            }
        }


        private void Button_Button_Click(object sender, EventArgs e)
        {
            

            Button clickedButton = sender as Button;
            if (clickedButton != null && clickedButton.Tag != null)
            {
                // Читаем индекс из Tag
                
                string selectedAnswerText = clickedButton.Text;
                if (selectedAnswerText == null)
                {
                    MessageBox.Show("Пожалуйста, выберите вариант ответа!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Проверяем правильность ответа
                if (selectedAnswerText == questions[currentQuestionIndex].Answer)
                {
                    questions.RemoveAt(currentQuestionIndex);
                    currentQuestionIndex--;
                    
                    score++;
                }
                else
                {
                    DisplayColors();
                    return;
                }
                // Переход к следующему вопросу или финал
                currentQuestionIndex++;
                if (currentQuestionIndex < questions.Count)
                {
                    DisplayQuestion();
                    ResetColors();
                }
                else
                {
                    MessageBox.Show($"Тест окончен!\nВаш результат: {score} из {questions.Count}", "Результаты", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    questions = new List<Question>(allquestions);
                    // Перезапуск теста при желании
                    currentQuestionIndex = 0;
                    DisplayQuestion();
                    ResetColors();
                    this.Close();
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (this.MdiParent is Form1_roditel parent)
            {
                var existingForm2 = parent.MdiChildren.OfType<Form2>().FirstOrDefault();
                if (existingForm2 == null)
                {
                    Form2 form2Form = new Form2();
                    form2Form.MdiParent = parent;
                    form2Form.FormBorderStyle = FormBorderStyle.None;
                    form2Form.Dock = DockStyle.Fill; // Занимает всё пространство
                    form2Form.Show();
                }
                else existingForm2.Show();
            }
            this.Close();
           
        }
        private void ResetColors()
        {
            button1.BackColor = SystemColors.Control;
            button2.BackColor = SystemColors.Control;
            button3.BackColor = SystemColors.Control;
            button4.BackColor = SystemColors.Control;
        }
    }
}
