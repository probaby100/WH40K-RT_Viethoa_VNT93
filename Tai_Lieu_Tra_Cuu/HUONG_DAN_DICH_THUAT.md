# HƯỚNG DẪN DỊCH THUẬT & CHUẨN HÓA KỸ THUẬT
## Dự án Việt hóa *Warhammer 40,000: Rogue Trader* (Bản `1.7.0.2260` — Base Game + DLC 1, 2, 3, 4 *Processional of the Damned*)

Tài liệu này là **quy chuẩn bắt buộc** cho toàn bộ đội ngũ/agent dịch thuật, biên tập và kiểm thử bản Việt hóa cho hai phiên bản:
- **`Dich 50`** (Việt hóa 50% thuật ngữ: câu văn/hội thoại/giải thích tiếng Việt trôi chảy, **giữ nguyên tên tiếng Anh** của các thuật ngữ tra cứu quan trọng như Class, Archetype, Origin, Skill, Talent, Ability, Vũ khí/Trang bị, Địa danh, Danh từ riêng 40K).
- **`Dich 100`** (Việt hóa 100% toàn phần: chuyển ngữ trọn vẹn sang tiếng Việt tự nhiên cho người chơi không cần biết tiếng Anh, đồng bộ tuyệt đối theo `THU_VIEN_THUAT_NGU.json`).

---

## 1. TRIẾT LÝ NGÔN NGỮ: "ĐỜI THƯỜNG SẮC GỌN — NGƯỜI 20 TUỔI ĐỌC 1 LẦN LÀ HIỂU"

### 1.1 Nguyên tắc cốt lõi
1. **Không rậm Hán-Việt, không cổ phong gượng gạo:** Tuyệt đối tránh kiểu dịch Hán-Việt nặng nề như *tiên hiệp/kiếm hiệp* (ví dụ tránh: *"bổn tọa"*, *"lệnh tôn"*, *"thần thức câu thông"*, *"tử vong tiên phong"*, *"huyết sắc thẩm phán giả"*). Một người Việt **20 tuổi đọc một lần phải hiểu ngay lập tức**, không phải dừng lại đoán nghĩa.
2. **Giữ trọng lượng *Grimdark* của Warhammer 40,000:** "Dễ hiểu" KHÔNG có nghĩa là cợt nhả hay ngôn ngữ mạng Gen Z (*"ảo ma"*, *"out trình"*, *"vãi chưởng"*). Ngữ khí Warhammer 40K đến từ **câu văn dứt khoát, lạnh, trang nghiêm, tàn nhẫn đúng chất sĩ quan, quý tộc, giáo sĩ hay dị giáo**.
3. **Dịch ý và nhịp thở, không dịch word-by-word:** Tiếng Anh/Nga trong Rogue Trader hay dùng câu ghép dài, đảo ngữ. Hãy tách nhịp câu bằng dấu phẩy, gạch ngang (`—`) hoặc chấm câu gọn gàng để thoại nghe như người thật nói, mô tả `{n}...{/n}` đọc mượt như tiểu thuyết hiện đại.
4. **Hài hòa giữa *Trang trọng cổ điển* (Imperium) và *Thực dụng đường phố* (Khoang dưới/Hải tặc):**
   - Quý tộc, Tướng lĩnh, Thẩm phán (`Abelard`, `Cassia`, `Heinrix`, `Solomorne`, `Pasqal`): lời nói có lễ nghi, chừng mực, rõ trên dưới.
   - Dân thường, binh lính tầng dưới, kẻ buôn lậu (`Idira`, `Jae`, `Einrich`, thủy thủ): giọng đời thường, bỗ bã, có phần gai góc.
   - Dị tộc / Thần thánh / Cổ vật (`Yrliet`, `Marazhai`, `Ulfar`, `Trazyn`, `Nomos`): giữ chất ngạo mạn, xa lạ hoặc cổ xưa đặc trưng của từng chủng tộc.

### 1.2 Bảng đối chiếu Đạt vs Chưa đạt

| Ngữ cảnh | Bản gốc (`enGB`) | Chưa đạt (Rậm Hán-Việt / Word-by-word) | **ĐẠT (Đúng chuẩn dự án)** |
|---|---|---|---|
| **Hội thoại Abelard** | `"With all due respect, Lord Captain — that order invites mutiny on the lower decks."` | *"Vô cùng kính cẩn thưa Thuyền trưởng Lãnh chúa — mệnh lệnh kia chiêu mời bạo loạn tại hạ tầng giáp bản."* | *"Thưa {rt_mf|Ngài|Phu nhân}, nói thẳng là lệnh đó sẽ châm ngòi nổi loạn ở các boong dưới đấy."* |
| **Miêu tả `{n}...{/n}`** | `{n}The Tech-Priest's mechadendrite twitches impatiently as binary cant crackles from his vox-grille.{/n}` | `{n}Xúc tu cơ khí của Kỹ thuật Tư tế giật động thiếu kiên nhẫn khi nhị phân ca vang ra từ màng loa vox của hắn.{/n}` | `{n}Cánh tay cơ khí của vị Tu sĩ Máy khẽ giật vì mất kiên nhẫn, tiếng tụng nhị phân rè rè phát ra từ lưới loa vox.{/n}` |
| **Mô tả chiêu thức (`Dich 100`)** | `Whenever the Warrior deals melee damage, they gain +1 stack of Bloodlust.` | `Bất cứ khi nào Chiến Sĩ tạo thành cận chiến thương tổn, họ thu hoạch +1 tầng Khát Huyết.` | `Mỗi khi Chiến binh gây sát thương cận chiến, nhân vật nhận +1 cộng dồn Khát Máu.` |
| **Mô tả chiêu thức (`Dich 50`)** | `Whenever the Warrior deals melee damage, they gain +1 stack of Bloodlust.` | `Bất cứ khi nào Warrior làm melee damage, họ nhận +1 stack Bloodlust.` | `Mỗi khi Warrior gây sát thương cận chiến, nhân vật nhận +1 cộng dồn Bloodlust.` |

---

## 2. CHÍNH SÁCH TÁCH BIỆT HAI PHIÊN BẢN: `Dich 50` vs `Dich 100`

Mọi thuật ngữ chính thức đều phải tra từ **`THU_VIEN_THUAT_NGU.json`** trước khi viết. Sự khác biệt giữa 2 bản nằm ở **tên danh từ riêng/tên tra cứu**, KHÔNG nằm ở ngữ pháp:

| Nhóm nội dung | Quy tắc **`Dich 50`** (Cho người quen build guide tiếng Anh) | Quy tắc **`Dich 100`** (Việt hóa 100%, thân thiện người không biết tiếng Anh) |
|---|---|---|
| **1. Lớp nhân vật & Nguồn gốc**<br>(`Archetype`, `Origin`, `Homeworld`) | **Giữ nguyên tiếng Anh**: `Warrior`, `Officer`, `Operative`, `Soldier`, `Bladedancer`, `Zealot` *(Tier 1 DLC 4)*, `Overseer`, `Arch-Militant`, `Vanguard`, `Grand Strategist`, `Assassin`, `Bounty Hunter`, `Master Tactician`, `Executioner`, `Exemplar`, `Commissar`, `Astra Militarum Commander`, `Ministorum Priest`, `Navy Officer`, `Noble`, `Crime Lord`, `Sanctioned Psyker`, `Arbitrator`, `Miraculist` *(DLC 4)*, `Voidborn`, `Forge World`... | **Việt hóa hoàn toàn** theo glossary: *Chiến binh*, *Sĩ quan*, *Đặc vụ*, *Xạ thủ*, *Vũ công Lưỡi kiếm*, *Cuồng Tín Đồ* *(Archetype Bậc 1 DLC 4 — tách biệt với `Tử vì đạo (Bậc 5)` của Conviction)*, *Đốc công*, *Chiến tướng*, *Tiên phong*, *Đại Chiến lược gia*, *Sát thủ*, *Thợ săn Tiền thưởng*, *Bậc thầy Chiến thuật*, *Đao phủ*, *Kỳ cựu*, *Chính ủy*, *Chỉ huy Astra Militarum*, *Giáo sĩ Ministorum*, *Sĩ quan Hải quân*, *Quý tộc*, *Trùm Tội phạm*, *Psyker Được chuẩn thuận*, *Thẩm phán Arbites*, *Sứ Giả Phép Màu* *(DLC 4)*, *Con nhà Không gian*, *Thế giới Lò rèn*... |
| **2. Chỉ số & Kỹ năng**<br>(`Characteristics`, `Skills`, viết tắt) | **Giữ nguyên tiếng Anh & viết tắt**: `Weapon Skill (WS)`, `Ballistic Skill (BS)`, `Strength (STR)`, `Toughness (TGH)`, `Agility (AGI)`, `Intelligence (INT)`, `Perception (PER)`, `Willpower (WP)`, `Fellowship (FEL)`, `Athletics`, `Awareness`, `Carouse`, `Coercion`, `Commerce`, `Demolition`, `Logic`, `Lore (Imperium)`, `Lore (Warp)`, `Lore (Xenos)`, `Medicae`, `Persuasion`, `Tech-Use`. | **Việt hóa dễ hiểu** theo glossary: *Cận chiến (WS)*, *Xạ kích (BS)*, *Sức mạnh (STR)*, *Sức bền (TGH)*, *Nhanh nhẹn (AGI)*, *Trí tuệ (INT)*, *Nhận thức (PER)*, *Ý chí (WP)*, *Uy tín (FEL)*, *Thể lực*, *Cảnh giác*, *Chịu đòn*, *Đe dọa*, *Thương mại*, *Chất nổ*, *Logic*, *Kiến thức (Imperium / Warp / Xenos)*, *Y học*, *Thuyết phục*, *Công nghệ*. |
| **3. Tên Chiêu thức, Talent, Buff** | **Giữ nguyên tên tiếng Anh** của Ability/Talent/Buff (đặc biệt trong tiêu đề và trong `{g|f:...}...{/g}`). Phần **mô tả cơ chế bên dưới dịch tiếng Việt sạch sẽ**. | **Việt hóa cả tên chiêu/talent lẫn mô tả** theo nguyên tắc rõ nghĩa, gọn (ví dụ: `Charge` → *Xung phong*, `Bring It Down!` → *Hạ gục nó!*, `Take Aim!` → *Ngắm bắn!*, `Zealous Throw` → *Cú Ném Cuồng Tín*, `Cluster Shot` → *Bắn Chùm*). |
| **4. Cơ chế chiến đấu cốt lõi** | Giữ các từ khóa hệ thống hay tra: `Action Points (AP)`, `Movement Points (MP)`, `Attack of Opportunity`, `Momentum`, `Heroic Act`, `Desperate Measure`, `Veil Degradation`, `Perils of the Warp`, `Profit Factor`, `Dogmatic / Iconoclast / Heretical`, `Exploit`, `Lethality`, `Overpenetration`, `Insanity` / `Kỹ năng Insanity`, `Halo` / `Halo Flare: Benediction & Malediction`, `Tenebral State`, `Projectile Redirection` *(DLC 4)*. Vẫn dịch các từ thông dụng trong câu (*damage* → sát thương, *armour* → giáp, *dodge* → né tránh, *parry* → đỡ đòn, *round* → vòng, *turn* → lượt). | Việt hóa toàn bộ từ khóa cơ chế theo glossary: *Điểm Hành động (AP)*, *Điểm Di chuyển (MP)*, *Đòn Đánh Cơ hội*, *Khí thế*, *Hành động Anh hùng*, *Nước cờ Tuyệt vọng*, *Suy thoái Bức màn*, *Hiểm họa từ Warp*, *Chỉ số Lợi nhuận*, *Giáo điều / Phá cách / Dị giáo*, *Điểm yếu*, *Độ chí mạng*, *Xuyên thấu*, *Điên Loạn / Kỹ năng Điên Loạn*, *Hào Quang / Bùng Nổ Hào Quang: Chúc Phúc & Nguyền Rủa*, *Trạng Thái U Ám*, *Đổi Hướng Đường Đạn* *(DLC 4)*. |
| **5. Vũ khí, Trang bị, Tàu chiến** | **Giữ nguyên tên mẫu/chủng loại đặc trưng** (`Bolter`, `Lasgun`, `Meltagun`, `Plasma Gun`, `Power Sword`, `Chainsword`, `Grenade Launcher`, `Shimmershield`, `Medikit`, `Stimm`, `Voidship`, `Macro-cannon`, `Lance`). Chỉ dịch bổ ngữ nếu cần cho tự nhiên. | **Việt hóa dễ đọc**, giữ âm gốc 40K đối với danh từ riêng thương hiệu (`Súng Bolter`, `Súng Laser`, `Súng Melta`, `Kiếm Năng lượng`, `Kiếm Xích`, `Súng Phóng Lựu`, `Khiên Ánh Quang`, `Bộ Cứu thương`, `Tàu Vũ trụ`, `Pháo Hạng nặng`, `Pháo Tia Lance`). |
| **6. Địa danh, Phe phái & Danh từ 40K** | **Giữ nguyên tiếng Anh**: `Koronus Expanse`, `Footfall`, `Dargonus`, `Janus`, `Kiava Gamma`, `Commorragh`, `Epitaph`, `Processional of the Damned`, `Ark Extremis`, `Teleportarium Halls`, `Imperium`, `God-Emperor`, `Adeptus Mechanicus`, `Adeptus Arbites`, `Inquisition`, `Aeldari`, `Drukhari`, `Necron`, `Chaos`, `Warp / Immaterium`, `Servitor`, `Vox`, `Cogitator`, `Auspex`, `Dataslate`, `Warrant of Trade`, `Rogue Trader`, `Lord Captain`. | **Việt hóa thống nhất theo glossary**: `Khu vực Koronus`, `Cảng Footfall`, `Đoàn Rước Kẻ Bị Nguyền` *(DLC 4)*, `Chiến hạm Ark Extremis`, `Đại sảnh Teleportarium`, `Đế chế Imperium`, `Thần Hoàng` *(cho `God-Emperor`, khác với `Hoàng Đế` cho `The Emperor`)*, `Hội Kỹ thuật Mechanicus`, `Tòa án Arbites`, `Tòa Thẩm tra`, `Chứng thư Thương mại`, `Thương nhân Tự do`, `Lãnh chúa Thuyền trưởng` (xem chính xác trong `THU_VIEN_THUAT_NGU.json`!). |
| **7. Hội thoại & Cốt truyện** | **Dịch 100% sang tiếng Việt tự nhiên**, chỉ giữ danh xưng/tên riêng/tổ chức (`Lord Captain`, `Rogue Trader`, `Imperium`, `Inquisition`, `Warp`, `Servo-skull`, `Vox`...) như cách đọc giả quen lore tiếng Anh thường dùng. | **Dịch 100% sang tiếng Việt tự nhiên**, hạn chế tối đa chêm từ tiếng Anh trừ tên riêng nhân vật/hành tinh và danh từ bất khả dịch đã quy định trong `THU_VIEN_THUAT_NGU.json`. |

### Ví dụ đối chiếu song song `enGB` → `Dich 50` → `Dich 100`
- **Nguồn (`enGB`):** `"The {g|Encyclopedia:CareerLeaderGlossary}Officer{/g} grants an ally an {g|Encyclopedia:ExtraTurn}extra turn{/g} with <u>(2 + {g|Encyclopedia:WarhammerFellowship}FEL{/g} {g|Encyclopedia:Bonus}bonus{/g})</u> {g|Encyclopedia:ActionPoints}action points{/g}."`
- **`Dich 50`:** `"{g|Encyclopedia:CareerLeaderGlossary}Officer{/g} ban cho một đồng minh thêm 1 {g|Encyclopedia:ExtraTurn}lượt phụ{/g} với <u>(2 + {g|Encyclopedia:Bonus}chỉ số cộng thêm{/g} {g|Encyclopedia:WarhammerFellowship}FEL{/g})</u> {g|Encyclopedia:ActionPoints}AP{/g}."`
- **`Dich 100`:** `"{g|Encyclopedia:CareerLeaderGlossary}Sĩ quan{/g} ban cho một đồng minh thêm 1 {g|Encyclopedia:ExtraTurn}lượt phụ{/g} với <u>(2 + {g|Encyclopedia:Bonus}hệ số cộng thêm{/g} {g|Encyclopedia:WarhammerFellowship}Uy tín{/g})</u> {g|Encyclopedia:ActionPoints}Điểm Hành động{/g}."`

---

## 3. MA TRẬN XƯNG HÔ & GIỌNG ĐIỆU NHÂN VẬT (PRONOUN & VOICE MATRIX)

Tiếng Anh chỉ có `you / I`, nhưng tiếng Việt và tiếng Nga (`ruRU`) phân biệt rạch ròi vai vế. **Khi dịch hội thoại, luôn nhìn cột `ruRU` (nếu có trong batch) để biết nhân vật đang dùng `вы` (kính trọng/giữ khoảng cách) hay `ты` (suồng sã/trên cơ/thân mật)**, đồng thời kết hợp bảng dưới đây.

> **Lưu ý thẻ giới tính Rogue Trader (`{rt_mf|...}`):**
> Khi NPC gọi chức danh/đại từ phụ thuộc giới tính của người chơi (như `Ngài / Phu nhân`, `Lãnh chúa / Nữ Lãnh chúa`, `ông / bà`, `anh / cô`, `chàng / nàng`, `hắn / ả`), **BẮT BUỘC dùng `{rt_mf|<nam>|<nữ>}`** (hoặc `{mf|<nam>|<nữ>}` nếu dòng gốc chỉ dùng `{mf|...}`).

### 3.1 Đồng hành (Companions — Base Game + DLC 1, 2, 3)

| Nhân vật (Giới tính / Phe) | Cách xưng (Self) | Cách gọi Rogue Trader (`ruRU` ref) | RT đáp lại (Thường / Thân / Căng thẳng) | Giọng điệu & Lưu ý đặc biệt |
|---|---|---|---|---|
| **Abelard Werserian** (Nam / Lão tướng Seneschal) | `tôi` / `thần` | `{rt_mf|Ngài|Phu nhân}` / `Lord Captain` (`Dich 50`) / `{rt_mf|Lãnh chúa|Nữ Lãnh chúa}` (`Dich 100`) (`вы`) | `ông` – `tôi` / thân tình hơn: `ông` – `ta` hoặc `chú` (nếu thích hợp, ưu tiên `ông`–`tôi` chuẩn sĩ quan) | Trung thành tuyệt đối, nghiêm nghị kiểu sĩ quan Hải quân lão luyện, đôi lúc càm ràm bảo bọc như người cha già nhưng luôn giữ lễ trên dưới. |
| **Sister Argenta** (Nữ / Adepta Sororitas) | `tôi` / `con` (khi cầu) | `{rt_mf|Ngài|Phu nhân}` / `Lord Captain` (`вы`, thân mật dần khi cùng chiến đấu) | `cô` / `Sơ Argenta` – `tôi` (Dogmatic: `Nữ tu`, quý mến: `cô`–`tôi`) | Sùng đạo rực lửa, thẳng thắn, coi trọng hành động hơn lời nói; dịu dàng bất ngờ với trẻ nhỏ và người yếu thế. |
| **Idira Tlass** (Nữ / Unsanctioned Psyker) | `tôi` (khi thân: `chị` hoặc `tôi`) | `Lord Captain` / `{rt_mf|Ngài|Phu nhân}` (`вы`; lúc lên cơn/thân thiết có thể buột miệng thân mật) | `cô` / `bà` (tùy ngữ cảnh, chuẩn nhất `cô`–`tôi`; Heretical/thô lỗ: `mụ` / `ngươi`) | Giọng bình dân, hay mỉa mai, phóng khoáng, thi thoảng rùng mình thì thầm như bị ám bởi tiếng nói từ Warp. |
| **Cassia Orsellio** (Nữ / Navigator quý tộc) | `tôi` / `thiếp` (chỉ nếu thoại tình cảm sâu đậm, mặc định `tôi`) | `{rt_mf|Ngài|Phu nhân}` / `Lord Captain` (`вы`) | `cô` / `Tiểu thư` (hoặc `em` khi đã mở tuyến tình cảm sâu) – `tôi` | Quý tộc cổ điển, thơ mộng, nhạy cảm với "sắc màu" tâm hồn; lúc đầu e dè ngây thơ, nhưng khi nắm quyền gia tộc thì rất cứng rắn. |
| **Pasqal Haneumann** (Nam / Tech-Priest Magos) | `tôi` / `đơn vị này` (khi nói kiểu nghi thức máy móc) | `{rt_mf|Ngài|Phu nhân}` / `{rt_mf|Chủ nhân|Nữ Chủ nhân}` / `Lord Captain` (`вы`) | `ông` / `Magos` – `tôi` (trừ khi chửi rủa: `ngươi`) | Lạnh lùng, rành mạch, dùng nhiều ẩn dụ cơ khí/nhị phân nhưng cực kỳ sâu cay và tự hào về tri thức Mechanicus. |
| **Heinrix van Calox** (Nam / Interrogator Inquisition) | `tôi` (khi yêu: `anh`) | `{rt_mf|Ngài|Phu nhân}` / `Lord Captain` (`вы`; romance riêng tư chuyển dần sang thân mật) | `anh` / `ông` / `Thẩm vấn viên` – `tôi` (romance: `em`/`anh`) | Lịch thiệp, điềm tĩnh, từng chữ đều cân nhắc và ẩn chứa dò xét; luôn giữ vỏ bọc băng giá của Tòa Thẩm tra. |
| **Jae Heydari** (Nữ / Cold Trader) | `tôi` (khi tán tỉnh: `em` hoặc giữ `tôi` tinh quái) | `shereen` (giữ nguyên hoặc kèm ngữ cảnh thương yêu), `Lord Captain` (`вы` kiểu khách sáo lả lơi) | `cô` – `tôi` (thân/tán tỉnh: `em`–`anh`/`tôi`; lạnh nhạt: `cô ta` / `ngươi`) | Lém lỉnh, hoa mỹ kiểu con buôn thành đạt, thích pha từ lóng thương trường và tán tỉnh nửa đùa nửa thật. |
| **Yrliet Lanaevyss** (Nữ / Aeldari Ranger) | `ta` (với người ngoài) / `tôi` (khi mở lòng dần với RT) | `elantach` (giữ nguyên từ Aeldari!), gọi người khác là `mon-keigh` (`ты`) | `cô` / `ngươi` (lúc đầu/Dogmatic: `ngươi`–`ta`; hòa hoãn/tôn trọng: `cô`–`tôi`) | Ngạo nghễ, xa cách, khinh miệt bản năng thô lậu của loài người nhưng tôn trọng sự thật và trực giác tâm linh. |
| **Ulfar** (Nam / Space Wolf Astartes) | `ta` | `Aett-Vater` / `ngươi` / `{rt_mf|Chiến hữu|Nữ Tướng}` (`ты` — kiểu chiến binh Bắc Âu ngang hàng!) | `ông` / `ngài` (nể trọng Astartes) hoặc `ngươi` (nếu cãi nhau) – `tôi` / `ta` | Hào sảng, ầm vang như sấm, thích nói bằng hình ảnh thơ ca chiến trận (saga), sói và định mệnh; coi thường kẻ hèn nhát. |
| **Marazhai Aezyrraesh** (Nam / Drukhari Dracon) | `ta` | `mon-keigh` / `{rt_mf|cưng|cô nàng}` / `ngươi` (`ты` — ngạo mạn, khiêu khích) | `ngươi` – `ta` (hoặc `hắn`/`gã`–`tôi` tùy lựa chọn thống trị/thỏa hiệp) | Độc địa, giễu cợt, khoái trá trên nỗi đau kẻ khác; mỗi câu đều như lưỡi dao tẩm độc. |
| **Kibellah** (Nữ / Death Cult Assassin — **DLC 1**) | `tôi` / `kẻ hầu` (nghi thức giáo phái) | `Domin` (giữ nguyên danh xưng Đấng Chủ tể của Death Cult!), `người` (`ты` — vừa tôn sùng vừa gần gũi định mệnh!) | `cô` / `em` (khi thân/romance) – `tôi` (lạnh lùng: `cô`–`ta`) | Tĩnh lặng, ám ảnh bởi cái chết và "Sợi chỉ Định mệnh"; lời nói ngắn, sắc, đầy tính nghi lễ và sự tận hiến tuyệt đối. |
| **Solomorne Anthar** (Nam / Arbites Proctor — **DLC 2**) | `tôi` | `Rogue Trader` / `Lord Captain` / `{rt_mf|Ngài|Phu nhân}` (`вы` — chuẩn mực công vụ) | `anh` / `ông` / `Thẩm phán` – `tôi` | Cứng rắn như sắt thép, sùng bái *Lex Imperialis*, ít nói thừa, đánh giá mọi thứ qua luật pháp và hiệu quả thực thi (cùng chó máy **Glaito**). |
| **Manipulus Eogunn** (Nam / Tech-Priest Manipulus — **DLC 3**) | `tôi` | `Rogue Trader` / `{rt_mf|Ngài|Phu nhân}` (`вы` — trang trọng, nhiệt thành kiểu học giả Mechanicus) | `ông` / `Manipulus` – `tôi` | Chuẩn mực Mechanicus nhưng giàu cảm xúc lo âu/khát khao hơn Pasqal (đặc biệt về servo-skull **Nuncius**). |
| **Incendia Chorda** (Nữ / Rogue Trader — Đồng hành/Đối thủ) | `ta` / `tôi` | `ngươi` / `{name} von Valancius` (`ты` — ngang hàng, lạnh lẽo xét nét) | `bà` / `ngươi` – `tôi` / `ta` | Cuồng tín đến rợn người, giọng bình thản nhưng mang hơi hướng phán xét của kẻ hành quyết. |
| **Calligos Winterscale** (Nam / Rogue Trader — Đồng hành/Đối thủ) | `ta` | `ngươi` / `người anh em` (`ты` — phóng khoáng, hung hãn) | `ông` / `ngươi` – `tôi` / `ta` | Bộc trực, khát máu chiến trường, khinh ghét thủ đoạn chính trị rườm rà. |

### 3.2 Các NPC chủ chốt & Sĩ quan cầu tàu

| Nhân vật | Cách xưng | Cách gọi RT (`ruRU`) | RT đáp lại | Ghi chú sắc thái |
|---|---|---|---|---|
| **Theodora von Valancius** | `ta` | `ngươi` / `kẻ kế vị` / `{rt_mf|cháu trai|cháu gái}` (`ты`) | `bà` / `Phu nhân Theodora` – `tôi` | Uy quyền, thực dụng, ngạo nghễ bậc tiền bối nắm trọn sinh sát gia tộc. |
| **Kunrad Voigtvir** | `tôi` (đầu game) → `ta` (khi phản bội) | `{rt_mf|Ngài|Phu nhân}` (`вы`) → `ngươi` (`ты`) | `ông`/`gã` – `tôi` → `ngươi` – `ta` | Ban đầu khúm núm lịch sự kiểu gia thần cáo già; sau lộ mặt nham hiểm, cay cú. |
| **Xavier Calcazar** (Lord Inquisitor) | `ta` | `ngươi` / `Thương nhân Tự do` (`ты` — bề trên tuyệt đối) | `Ngài` / `Lãnh chúa Thẩm tra` – `tôi` (hoặc `ông`/`ngươi` khi đối đầu) | Thâm sâu, điềm đạm đến đáng sợ; luôn nói như thể đã nhìn thấu mọi nước cờ của bạn. |
| **Trazyn the Infinite** (**DLC 3** — Necron Overlord) | `ta` | `bạn` / `đồng nghiệp` / `ngươi` (`вы` kiểu trịch thượng lịch lãm hoặc `ты` khi thích thú) | `ông` / `ngươi` – `tôi` / `ta` | Uyên bác, dí dỏm, khinh đời nhưng đầy hào hứng của một nhà sưu tầm cổ vật tỉ năm tuổi. |
| **Nomos** (Thực thể máy tính tàu) | `chúng tôi` / `chúng ta` (số nhiều!) | `{rt_mf|Ngài|Phu nhân}` / `người dẫn đường` (`вы`) | `ngươi` / `Nomos` – `ta`/`tôi` | Ngây thơ như trẻ mới sinh xen lẫn trí tuệ lượng tử siêu việt; luôn dùng ngôi số nhiều (`chúng tôi`) cho bản thân. |
| **Janris Danrok** (High Factotum) | `tôi` / `thần` | `{rt_mf|Ngài|Phu nhân}` / `Lord Captain` (`вы`) | `ông` / `Danrok` – `tôi` | Nhanh nhẹn, hóm hỉnh, sành sỏi tiền bạc và lễ nghi; trung thành kiểu quản gia quý tộc. |
| **Vigdis / Ravor / Weisz / Clementia / Sauerback** | `tôi` / `thần` | `{rt_mf|Ngài|Phu nhân}` / `Lord Captain` (`вы`) | `ông`/`bà`/`cô` + chức danh – `tôi` | Giữ đúng tác phong sĩ quan cao cấp trên cầu tàu (tuyệt đối tôn kính, phân cấp rõ). |
| **Einrich Monteg** (**DLC 1**) | `tôi` → `ta` | `Lord Captain` (`вы` khi giả vờ) → `ngươi` (`ты` khi lột mặt nạ) | `ông`/`anh` – `tôi` → `ngươi` – `ta` | Ban đầu chất phác, khôn khéo kiểu thợ mỏ/công nhân tàu; sau mang cuồng tín Genestealer. |
| **Seberian von Valancius & Juvenna** (**DLC 3**) | `ta` / `tôi` | `ngươi` / `hậu duệ` / `{rt_mf|Ngài|Phu nhân}` | Tùy ngữ cảnh ký ức / đối chất | Kiểm tra cột `context` & `ruRU` trong từng chuỗi DLC 3 để giữ đúng mạch hồi ức vs hiện tại. |

### 3.3 Đồng hành Đặc biệt, Địch thủ & NPC Cốt truyện (Base + DLC 1–3)

| Nhân vật | Cách xưng | Cách gọi RT (`ruRU`) | RT đáp lại | Ghi chú sắc thái |
|---|---|---|---|---|
| **Nocturne of Oblivion** (Harlequin — Đồng hành ẩn) | `ta` / `kẻ diễn` | `ngươi` / `người lữ hành` / ẩn dụ sân khấu (`ты`) | `ngươi` / `ông` – `tôi` / `ta` | Nói bằng thơ ẩn dụ, chơi chữ bí hiểm kiểu đoàn kịch Harlequin Cegorach; giữ nhịp câu bay bổng nhưng không khó hiểu. |
| **Uralon the Cruel** (Word Bearer Dark Apostle — Tuyến Heretic) | `ta` | `ngươi` / `Kẻ được Chọn` (`ты`) | `ngươi` / `Tông đồ` – `ta`/`tôi` | Khí chất cuồng bạo, sùng bái Chaos Undivided, trầm hùng như lời sấm truyền tà giáo. |
| **Maive** (**DLC 2** — Hành tinh Thassera) | `tôi` / `em` (tùy ngữ cảnh hầu gái/quý tộc giả) | `{rt_mf|Ngài|Phu nhân}` / `Lãnh chúa` (`вы`) | `cô` / `em` – `tôi` / `ta` | Khi còn trong vỏ bọc người hầu/quý tộc hành tinh phong kiến: nhút nhát, giữ lễ; chú ý mạch truyện Thassera. |
| **Vladaym Tocara the Liege** (Chúa tể Footfall) | `ta` / `tôi` | `Rogue Trader` / `{rt_mf|Ngài|Phu nhân}` (`вы` xã giao, đôi lúc `ты` kẻ cả) | `ông` / `Lãnh chúa Tocara` – `tôi` | Lão luyện, lọc lõi kiểu trùm cảng chợ đen nhưng biết cân đo quyền lực. |
| **Hieronymus Doloroso** (Giám mục Drusian) | `tôi` / `lão tăng` (tránh dùng *bần đạo* kiểu tiên hiệp) | `{rt_mf|Ngài|Phu nhân}` / `con chiên` (`вы` hoặc `ты` bề trên tôn giáo) | `Đức cha` / `Giám mục` – `tôi` | Trầm ấm, uy nghi, nói năng thấm đẫm giáo lý Drusus. |
| **Prefect Inscribia Vultur & Marshal Gregoras Strachs** (**DLC 2**) | `tôi` | `Rogue Trader` / `{rt_mf|Ngài|Phu nhân}` (`вы`) | `Bà Prefect` / `Thống chế` – `tôi` | Lạnh lùng, máy móc kiểu quan liêu Administratum và kỷ luật sắt Arbites. |
| **Izdrig Batoshski & Vedka Dunawski** (**DLC 3**) | `tôi` | `{rt_mf|Ngài|Phu nhân}` / `Lord Captain` (`вы` hoặc `ты` đồng ngũ) | `ông`/`bà`/`Đại tá`/`Thuyền trưởng` – `tôi` | Sĩ quan/lính kỳ cựu kẹt trong biến cố DLC 3; lời nói thực tế, căng thẳng sinh tồn. |
| **Tervantias the Archmachinator & Muaran** | `ta` | `mon-keigh` / `elantach` / `vật thí nghiệm` (`ты`) | `ngươi` – `ta`/`tôi` | Tervantias điên loạn kiểu bác học Drukhari; Muaran cao ngạo lạnh lùng kiểu Farseer Aeldari. |
| **Edge of Daybreak** (Chúa tể Biến chuyển — Tzeentch) | `ta` | `phàm nhân` / `ngươi` (`ты`) | `ngươi` – `ta` | Thì thầm cám dỗ, mập mờ, đa tầng nghĩa. |

### 3.3b Dàn nhân vật DLC 4 (*Processional of the Damned*) — Ma trận Xưng hô Bắt buộc

| Nhân vật (Giới tính / Phe) | Cách xưng (Self) | Cách gọi Rogue Trader (`ruRU` ref) | RT đáp lại | Giọng điệu & Lưu ý đặc biệt |
|---|---|---|---|---|
| **Stella** (Nữ / Miraculist Companion) | `tôi` | `người` và **`Người Bảo Hộ {name}`** (`Dich 100`) / **`Keeper {name}`** (`Dich 50`) | `cô` – `tôi` (chuẩn); hoặc `cô`/`ngươi` – `ta` ở lựa chọn Dogmatic/lạnh | Mẫn cảm, sùng tín pha nội tâm giằng xé; **khóa cứng** danh xưng `Người Bảo Hộ {name}` / `Keeper {name}`. |
| **Aegis** (Nữ / Khía cạnh song hành của Stella) | `ta` | `ngươi` | `cô` – `tôi` (chuẩn); hoặc `cô`/`ngươi` – `ta` khi Dogmatic/căng thẳng | Uy nghiêm, quyết liệt, tách bạch rõ với giọng nhẹ nhõm đời thường của Stella. |
| **Confessor Bernart Bhattis** (Nam / Cha Giải tội Ecclesiarchy) | `tôi` / `kẻ hèn` | `{rt_mf|Ngài|Phu nhân}` / `Rogue Trader` (`вы`) | `ông` / `Cha` – `tôi` | Già nua, thận trọng, mang nặng gánh trách nhiệm giám hộ Stella; giọng đạo mạo của giáo sĩ kỳ cựu. |
| **Confessor Claudius** (Nam / Cha Giải tội Ecclesiarchy) | `tôi` | `Rogue Trader` / `{rt_mf|Ngài|Phu nhân}` (`вы`) | `ông` / `Cha` – `tôi` | Khiêm nhường, tận tâm chăm lo tín đồ trên vùng nghĩa địa tàu. |
| **Lucius** (Nam / Corrupted Miraculist — Phản diện) | `ta` / `tôi` | `ngươi` hoặc `{rt_mf|Ngài|Phu nhân}` tùy thế đối đầu | `hắn` / `ngươi` – `ta`/`tôi` | Kiêu ngạo, cuồng vọng, giả tạo thánh thiện trước khi lộ bản chất tha hóa. |
| **Inquisitor Sarianna de Karst** (Nữ / Ordo Malleus) | `tôi` / `ta` | `{rt_mf|Ngài|Phu nhân}` / `ngươi` (tùy ngữ cảnh hồi ức & nhật ký) | `bà` / `cô` / `Thẩm phán de Karst` – `tôi` | **Lưu ý giới tính Nữ**, thuộc Ordo Malleus; quyết đoán, mang bi kịch di sản liên quan tới Stella. |
| **Weaver of Tapestries** (Nam / Boss — Herald of Tzeentch) | `ta` | `ngươi` / `phàm nhân` (`ты`) | `ngươi` – `ta` | Giọng quỷ quyệt, trêu ngươi bằng ẩn dụ dệt định mệnh của Tzeentch. |
| **Metasurgeon** (Nam / Boss Genetor tại *Ark Extremis*) | `ta` / `đơn vị này` | `ngươi` (`ты`) | `ngươi` / `hắn` – `ta`/`tôi` | Tu sĩ Genetor tha hóa, ám ảnh phân tách xác thịt và thí nghiệm tàn nhẫn. |
| **First Stitcher Libius & Keeper Awl (Stitcher)** (Nam / Giáo phái Khâu Vá) | Libius: `ta`; Keeper Awl: `tôi`/`kẻ hầu` | `ngươi` / `kẻ dẫn đường` (`Libius`); `{rt_mf|Ngài|Phu nhân}` (`Keeper Awl`) | `ngươi` / `hắn` – `ta`/`tôi` | Libius điềm tĩnh rợn người; Keeper Awl phục tùng nghi thức *Stitcher* méo mó. |
| **Litanists: Ruth (`Ruthe`), Andris (`Andrys`), Teth (`Teph`)** (Nữ / Cư dân & Ứng viên Litanist) | `tôi` | `{rt_mf|Ngài|Phu nhân}` / `Rogue Trader` (`вы`) | `cô` / `bà` – `tôi` | Đều là **Nữ** (`enGB` hiển thị là `Ruthe`, `Andrys`, `Teph`). `Ruth` ăn nói bỗ bã, thẳng ruột ngựa tầng dưới; `Teth` điềm đạm kiểu y sư; `Andris` sùng tín, kiên định. |

### 3.4 Quy tắc phân biệt `The Emperor` và `God-Emperor` (Bắt buộc)

Nguyên tác tiếng Anh phân chia rất rõ sắc thái tôn giáo giữa **`The Emperor`** (trung tính, hành chính, pháp luật, đời thường hoặc từ nhân vật không đặt nặng tín ngưỡng) và **`God-Emperor`** (tôn sùng, cuồng tín, cầu nguyện — đặc biệt từ Sister Argenta, giới giáo sĩ Ecclesiarchy, kinh thánh Đế chế). Mọi chuỗi dịch bắt buộc tuân thủ **đối xứng 1-1** theo nguyên tác:

| Nguyên tác (`enGB`) | **`Dich 100`** (Thuần Việt) | **`Dich 50`** (Giữ thuật ngữ tra cứu) | Ghi chú sắc thái & Ngoại lệ |
|---|---|---|---|
| **`The Emperor`** *(trung tính)* | **`Hoàng Đế`** | **`Hoàng Đế`** *(giữ nguyên tên chiêu/vật phẩm như `Word of the Emperor`, `Emperor's Tarot`)* | Tuyệt đối **không** tự ý thêm chữ *Thần* khi nguyên tác không có `God-`. |
| **`The Emperor of Mankind`** | **`Hoàng Đế Nhân loại`** | **`Hoàng Đế`** / **`Hoàng Đế Nhân loại`** | Dùng khi nguyên tác ghi rõ `of Mankind` / `of Humanity`. |
| **`God-Emperor`** *(tôn sùng)* | **`Thần Hoàng`** | **`God-Emperor`** | Bản 100% đồng nhất **100%** thành **`Thần Hoàng`** (không dùng `Thần Hoàng Đế`, `Thần-Hoàng Đế`, `Thần Đế`). Bản 50% giữ nguyên **`God-Emperor`** để người chơi dễ tra cứu, không tụt xuống `Hoàng Đế`. |
| **`God-Emperor of Mankind` / `Humanity`** | **`Thần Hoàng Nhân loại`** | **`God-Emperor của Nhân loại`** | Chỉ thêm `Nhân loại` khi bản gốc thực sự có `of Mankind` / `of Humanity`. |
| **`{g\|Encyclopedia:EmperorGlossary}God-Emperor{/g}`** | **`{g\|Encyclopedia:EmperorGlossary}Thần Hoàng{/g}`** | **`{g\|Encyclopedia:EmperorGlossary}God-Emperor{/g}`** | Luôn bám đúng chữ hiển thị bên trong thẻ gốc, **không** thay cứng bằng `Hoàng Đế Nhân loại`. |
| **`Throne take me`** *(cảm thán)* | **`Lạy Ngai Vàng`** / **`Ngai Vàng chứng giám`** | **`Lạy Ngai Vàng`** / **`Ngai Vàng chứng giám`** | Không dịch thoát sang `Thần Hoàng`. |

---

## 4. QUY TẮC THẺ ĐỘNG & ĐỊNH DẠNG OWLCAT (`Code.dll` VERIFIED)

Mọi chuỗi dịch **BẮT BUỘC** vượt qua bộ kiểm tra tự động trong `batch_tools.py` và `validate_and_build.py`. Dưới đây là quy tắc chuẩn xác lấy trực tiếp từ mã nguồn engine C# của game (`Kingmaker.TextTools.*`):

### 4.1 Thẻ phân giới tính: `{rt_mf|nam|nữ}` và `{mf|nam|nữ}`
1. **Cách engine hoạt động khi chọn `esES`:** Engine của Owlcat **không hề đổi logic theo ngôn ngữ** (`MaleFemaleTemplate` & `RtMaleFemaleTemplate`). Tham số thứ nhất luôn là **Nam (`0`)**, tham số thứ hai luôn là **Nữ (`1`)**.
2. **Phân biệt 2 thẻ:**
   - **`{rt_mf|<nam>|<nữ>}`**: Luôn tra giới tính của **Rogue Trader (người chơi chính)**, bất kể ai đang nói hoặc đang thực hiện hành động.
     - *Ví dụ đúng:* `"{rt_mf|Lãnh chúa|Nữ Lãnh chúa}"`, `"{rt_mf|Ngài|Phu nhân}"`, `"{rt_mf|ông|bà} ấy"`, `"{rt_mf|anh|cô} ta"`.
   - **`{mf|<nam>|<nữ>}`**: Tra theo `GameLogContext.SourceEntity ?? DialogController.ActingUnit ?? MainCharacterEntity`. Trong lời thoại thông thường nó chính là Rogue Trader, nhưng trong *skill-check bark* của đồng hành thì là giới tính **người thực hiện**.
     - **Khi tiếng Việt KHÔNG phân giới tính ở đoạn đó** (như động từ chia giống của tiếng Nga/Tây Ban Nha kiểu `победил{mf||а}` hay `cansad{mf|o|a}`, hoặc đại từ `"tôi"`, `"bạn"`): **bỏ thẻ `{mf|...}` dư thừa** và viết tiếng Việt tự nhiên (ví dụ: `"Bạn đã mệt"` thay vì `"Bạn đã mệt{mf||}"`).
     - **Khi bản gốc hoặc ngữ cảnh tiếng Việt BẮT BUỘC phân giới tính** (xưng hô `Ngài / Phu nhân`, `anh / cô`, `ông / bà`, `chàng / nàng`): giữ đủ 2 vế `{mf|<nam>|<nữ>}` hoặc `{rt_mf|<nam>|<nữ>}`!
3. **3 ĐIỀU CẤM TUYỆT ĐỐI:**
   - **CẤM dùng 3 dấu gạch đứng `|`** kiểu lỗi bản Tây Ban Nha gốc (`{mf||enemigo|enemiga}`) — game chỉ có 2 giới (`Male=0, Female=1`), vế thứ 3 bị bỏ phí và vế 1 thành rỗng! Luôn chỉ dùng đúng **1 dấu `|`** (`{mf|nam|nữ}` hoặc `{rt_mf|nam|nữ}`).
   - **CẤM lồng thẻ `{...}` bên trong `{mf|...}` hoặc `{rt_mf|...}`!** Bộ phân tích `BaseTextTemplateEngine.Process` quét phẳng 1 lượt — gặp `{` bên trong sẽ ngắt lỗi và in nguyên mã thô ra màn hình!
     - **SAI:** `{mf|{g|Encyclopedia:RogueTrader}Nam tước{/g}|Nữ Nam tước}`
     - **ĐÚNG:** `{g|Encyclopedia:RogueTrader}{mf|Nam tước|Nữ Nam tước}{/g}`
   - **CẤM quên viết hoa vế thứ hai** nếu thẻ đứng đầu câu hoặc đầu danh hiệu (`{rt_mf|Ngài|Phu nhân}`, không viết `{rt_mf|Ngài|phu nhân}`).

### 4.2 Thẻ điều kiện hội thoại: `{nc|<true>|<false>}` và `{count_form|<1>|<nhiều>}`
- **`{nc|<nếu_đúng>|<nếu_sai>}`**: Đọc component `DialogueNodeTagConditionsChecker` gắn trên node hội thoại đó. Nếu bản gốc `enGB` có `{nc|A|B}`, **bắt buộc phải dịch cả 2 vế** thành `{nc|<dịch A>|<dịch B>}` (nếu vế B gốc rỗng như `{nc|A|}`, vẫn giữ `{nc|<dịch A>|}`). Tuyệt đối **không tự thêm `{nc|...}`** vào dòng gốc không có!

### 4.3 Thẻ Tooltip & Nhật ký hành trình: `{g|...}...{/g}`, `{d|...}...{/d}`
- **Phần khóa sau dấu `|` là ID/GUID của hệ thống — GIỮ NGUYÊN TỪNG KÝ TỰ, KHÔNG ĐƯỢC DỊCH!**
  - `{g|Encyclopedia:ShockDamage}sát thương sốc{/g}` → ĐÚNG (`Encyclopedia:ShockDamage` giữ nguyên).
  - `{g|f:613246cc28464ade9845da9b30dc65c3}Trường Điện từ{/g}` → ĐÚNG (`f:<guid>` giữ nguyên).
  - `{g|ib:Medikit}bộ cứu thương{/g}` → ĐÚNG (`ib:Medikit` giữ nguyên).
  - `{d|Encyclopedia:Prologue_WentBack}quay lại cứu người sống sót{/d}` → ĐÚNG (`d|Encyclopedia:...` giữ nguyên).
- Luôn đảm bảo đóng mở đủ cặp `{g|...}` ↔ `{/g}` và `{d|...}` ↔ `{/d}`.

### 4.4 Thẻ Biến động, Công thức & Nhật ký Chiến đấu (GIỮ NGUYÊN TÊN THẺ)
Tuyệt đối **không dịch, không đổi chữ hoa/thường, không sửa lỗi chính tả của Dev bên trong ngoặc nhọn**:
- **Tên nhân vật & Thú cưng:** `{name}`, `{rt_name}`, `{petname}`, `{petName}`.
- **Công thức UIProperty & Chỉ số:** `{uip|ArmorBonus|cdd522da57e84708933db6908f8b79ea}`, `{uip|LogicBonuss|...}` (giữ nguyên cả chữ `LogicBonuss` sai chính tả của Dev!), `{unit_stat|WarhammerPerception|bonus}`, `{unit_stat|WarhammerBallisticSkill}`.
- **Tham số C# & Biến Combat Log:** `{0}`, `{1}`, `{2}`, `{text}`, `{second_text}`, `{description}`, `{target}`, `{source}`, `{count}`, `{result_damage}`, `{damage.type}`, `{critical_hit}`, `{mod}`, `{dc}`, `{chance_dc}`, `{attacks_count}`, `{attack_number}`, `{ricochet}`, `{veil}`, `{veil_state}`, `{veil_delta_value}`, `{veil_value}`, `{roll}`, `{Penetration}`, `{momentum}`, `{momentum_delta_value}`, `{momentum_value}`, `{total_hit.chance}`, `{overpenetration}`, `{push}`, `{portraits_path}`, `{armour.damage_reduce}`, `{armour.dodge}`.
- **Nút bấm & Ngắt dòng:** `{bind|...}`, `{console_bind|...}`, `{mouse_icon|...}`, `{br}`.

### 4.5 Thẻ dẫn truyện & Rich-Text TextMeshPro (`<...>`)
- **`{n}...{/n}`**: Dẫn truyện / mô tả hành động. Giữ cân bằng cặp `{n}` và `{/n}`. Lưu ý trong game dấu ngoặc kép thoại nằm ngoài `{n}...{/n}`, ví dụ: `{n}Abelard cau mày.{/n} "Tôi phản đối."`
- **Rich-text HTML/TMP:** Bảo toàn nguyên vẹn toàn bộ cặp thẻ `<b>...</b>`, `<i>...</i>`, `<u>...</u>` (nhất là công thức `<u>(...)</u>`), `<indent=5%>...</indent>`, `<color=#...>...</color>`, `<size=...>...</size>`, `<link="...">...</link>`, `<uppercase>...</uppercase>`, `<align="...">...</align>`, `<nobr>...</nobr>`, `<alpha=...>`, `<br>`, `<sprite ...>`.
- **Thẻ chữ góc nhọn nguyên văn (KHÔNG phải HTML):** Trong `enGB` có 7 khóa chứa thẻ chữ nghĩa dùng dấu `<>` nguyên văn của Cogitator/máy (`<unknown>`, `<UnknownIndividual>`, `<THREAT IDENTIFIED>`, `<ARCHMAGOS VANE-418: ...>`, `<THREAT NOT IDENTIFIED>`, `<ACCESS DENIED>`, `<ERROR>`, `<identifying>`) — giữ cấu trúc `<...>` và dịch nội dung thông điệp bên trong theo ngữ cảnh máy móc tương ứng.

### 4.6 Xử lý các chuỗi dị biệt từ nguồn gốc `enGB.json` (`v1.7.0.2260`)
1. **Chuỗi rỗng `""`:** Nếu cả `enGB` và `ruRU` đều rỗng, giữ nguyên `""`. Nếu `enGB` rỗng nhưng `ruRU` có nội dung thực, **dịch trực tiếp từ `ruRU`**.
2. **Ký tự Cyrillic lẫn trong chữ Latin ở bản gốc (lỗi bàn phím Dev Nga):** Ví dụ `Jaе` (chữ `е` Cyrillic), `abilitу` (`у` Cyrillic), `сonvulsion` (`с` Cyrillic), `ORD-037/ЗN` (`З` Cyrillic), `ТR-3` (`Т` Cyrillic). Khi dịch sang tiếng Việt, **chuẩn hóa thành chữ Latin sạch** (`Jae`, `ORD-037/3N`, `TR-3`).
3. **Chuỗi `[draft]` / `[Draft]` / `[DRAFT]` hoặc chữ Nga sót lại ở `enGB`:**
   - Nếu là marker `[draft]` trơn không có nội dung (`29c2d480-6d0f-4437-ad27-08ed58e364c8`, `e92d40d1-256f-406a-9b1e-58f098b665a4`), map về `""`.
   - Với tất cả hội thoại, bark, quest, lore hoặc UI thật có tiền tố `[draft]` (kể cả chuỗi DLC 4 có chữ Nga dev summary trong `enGB`), **gỡ sạch tiền tố `[draft]`** và dịch tự nhiên theo `enGB` + `ruRU` trong context graph!
4. **Chuỗi test bảng chữ cái (`5e0d07d2-9a14-43d8-b7d0-1fb7a3525d29`):** Giữ nguyên ký tự và `{}` để kiểm tra font.
5. **Tên ngôn ngữ trong Menu Cài đặt (`5004433f-9b9d-435a-aa1f-ed2c0340d621`):** Bản gốc là `"Español"` → Đổi thành `"Tiếng Việt"`.

---

## 5. QUY TRÌNH TRÍCH XUẤT NGỮ CẢNH, ĐÓNG GÓI MOD `v1.3.0` & KIỂM THỬ 7-GATE QA

Để đảm bảo **xưng hô không bao giờ bị gãy, mạch hội thoại khớp 100% và không bao giờ dịch sót**, toàn bộ quy trình cập nhật lên `v1.7.0.2260` (Mod `v1.3.0`) tuân thủ vòng lặp chuẩn sau:

1. **KHÔNG BAO GIỜ lấy chuỗi rời rạc theo UUID ngẫu nhiên.** Mọi chuỗi mới/sửa đổi được trích xuất kèm ngữ cảnh từ `blueprints-pack.bbp`, `blueprint.assets` (`node[0]`) và `*_mechanics.scenes` theo đúng thứ tự duyệt cây hội thoại (DFS: `FirstCue` → `Continue` → `AnswersList` → `Answer` → `NextCue`) hoặc nhóm chức năng liền mạch (Archetypes/Abilities, Items, Quests, UI/Encyclopedia).
2. **Đọc ngữ cảnh trượt 25 dòng & dịch song song 2 bản (`VietHoa_100` & `VietHoa_50`):**
   - Mỗi lô mang đầy đủ `speaker`, `speaker_gender`, `listener`, `area`, `ruRU` (để soi `вы`/`ты`), `{g|f:...}` tooltip metadata và cửa sổ `25` dòng liền trước.
   - Đối chiếu `THU_VIEN_THUAT_NGU.json` với mọi tên Class/Archetype, Skill, Ability, Faction, Địa danh và ma trận xưng hô.
3. **Đóng gói nhị phân & Cập nhật Phông chữ / Assembly (`Mod v1.3.0`):**
   - Hợp nhất `77.552` chuỗi không đổi nguyên bản + `8.477` chuỗi thêm mới + `72` chuỗi cập nhật (lược bỏ `58` khóa cũ và giữ `9` khóa đã sạch Latin), sửa 4 lỗi markup gốc của Owlcat và đóng gói thành **`Viet_Hoa_UMM/Mods/VietHoa_100/Data/vi_strings.bin`** và **`Viet_Hoa_UMM/Mods/VietHoa_50/Data/vi_strings.bin`** (định dạng **`VIS1` v1 nén gzip**, khớp tuyệt đối **`86,110 / 86,110`** khóa theo đúng thứ tự `enGB.json` bản `1.7.0.2260`).
   - Cập nhật **`fonts_pack.bin`** (`VIFN` v2) với đầy đủ **`54` bộ phông chữ SDFAA** (bổ sung `PaperFont_Glow` `2048×2048`, `416` ký tự, 12/12 nhóm dấu tiếng Việt) và biên dịch `VietHoa_100.dll` / `VietHoa_50.dll` bản **`v1.3.0`** tương thích cả Steam/GOG/Epic/Steam Deck Doorstop UMM và Xbox Game Pass PC (`OwlcatUnityModManager`).
4. **Kiểm thử tự động 7-Gate QA (`0` lỗi trên toàn bộ `86,110` khóa của cả 2 gói):**
   - Gate 1: Khớp `86,110 / 86,110` khóa & thứ tự, bảo toàn `77,552` chuỗi cũ, loại bỏ `58` khóa cũ.
   - Gate 2: Khớp 100% thẻ `{0}`, `{uip|...}`, `{unit_stat|...}`, `{g|...}`, `{d|...}`, `{n}`, `{nc|...}`, `{rt_mf|...}`, `{mf|...}` và thẻ HTML/TMP (chặn lồng `{` trong `{mf|}`/`{rt_mf|}` và `{mf|||}`).
   - Gate 3: Đồng nhất `The Emperor` (`Hoàng Đế`) vs `God-Emperor` (`Thần Hoàng` / `God-Emperor`), khóa thuật ngữ DLC 4 (`Cuồng Tín Đồ` vs `Tử vì đạo (Bậc 5)`, `Sứ Giả Phép Màu`, `Đoàn Rước Kẻ Bị Nguyền`, `Điên Loạn`, `Hào Quang`, `Trạng Thái U Ám`, `Súng Phóng Lựu`, `Khiên Ánh Quang`).
   - Gate 4–7: Sạch MT calque & sạch `(Term)` trong `VietHoa_100` (trên `8,558` chuỗi mới/sửa), chuẩn UTF-8 NFC, `0` Cyrillic rò rỉ, `0` `[draft]` thừa, kiểm soát tỷ lệ độ dài thoại và nhất quán xưng hô xuyên suốt cây DFS (bao gồm ma trận Stella & Aegis).
