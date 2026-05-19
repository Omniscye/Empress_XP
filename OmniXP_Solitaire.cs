using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Empress.XP
{
    public partial class EmpressXPPlugin
    {
        private class Card
        {
            public int Suit;
            public int Rank;
            public bool FaceUp;
            public string GetDisplay()
            {
                string r = Rank == 1 ? "A" : Rank == 11 ? "J" : Rank == 12 ? "Q" : Rank == 13 ? "K" : Rank.ToString();
                string s = Suit == 0 ? "â™¥" : Suit == 1 ? "â™¦" : Suit == 2 ? "â™£" : "â™ ";
                return r + s;
            }
            public Color GetColor() => (Suit == 0 || Suit == 1) ? Color.red : Color.black;
        }

        private List<Card> _deck = new List<Card>();
        private List<Card>[] _tableau = new List<Card>[7];
        private List<Card>[] _foundations = new List<Card>[4];
        private List<Card> _waste = new List<Card>();

        private Card _selectedCard = null;
        private int _selectedSourceType = -1;
        private int _selectedSourceIndex = -1;

        void InitSolitaire()
        {
            _deck.Clear(); _waste.Clear();
            _foundations = new List<Card>[4]; for (int i = 0; i < 4; i++) _foundations[i] = new List<Card>();
            _tableau = new List<Card>[7]; for (int i = 0; i < 7; i++) _tableau[i] = new List<Card>();

            for (int s = 0; s < 4; s++) for (int r = 1; r <= 13; r++) _deck.Add(new Card() { Suit = s, Rank = r, FaceUp = false });

            System.Random rng = new System.Random();
            int n = _deck.Count;
            while (n > 1) { n--; int k = rng.Next(n + 1); var t = _deck[k]; _deck[k] = _deck[n]; _deck[n] = t; }

            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Card c = _deck[0]; _deck.RemoveAt(0);
                    if (j == i) c.FaceUp = true;
                    _tableau[i].Add(c);
                }
            }
        }

        void DrawSolitaireContent()
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("New Game")) InitSolitaire();
            GUILayout.Label(_selectedCard != null ? "Place card..." : "Select a card", new GUIStyle(GUI.skin.label) { normal = { textColor = Color.black } });
            GUILayout.EndHorizontal();

            Rect area = GUILayoutUtility.GetRect(680, 430);
            GUI.BeginGroup(area);
            float cw = 60; float ch = 80; float gap = 20; float topY = 20; float tabY = 120;

            Rect deckRect = new Rect(10, topY, cw, ch);
            if (GUI.Button(deckRect, _deck.Count > 0 ? "" : "X", _styleCard))
            {
                if (_deck.Count > 0) { Card c = _deck[0]; _deck.RemoveAt(0); c.FaceUp = true; _waste.Add(c); }
                else { _deck.AddRange(_waste); _waste.Clear(); foreach (var c in _deck) c.FaceUp = false; }
                _selectedCard = null;
            }
            if (_deck.Count > 0) GUI.DrawTexture(new Rect(deckRect.x + 3, deckRect.y + 3, cw - 6, ch - 6), _texXPBlue);

            Rect wasteRect = new Rect(10 + cw + gap, topY, cw, ch);
            if (_waste.Count > 0)
            {
                Card c = _waste.Last();
                DrawCard(wasteRect, c, () => { _selectedCard = c; _selectedSourceType = 1; });
            }

            for (int i = 0; i < 4; i++)
            {
                Rect fRect = new Rect(300 + i * (cw + gap), topY, cw, ch);
                Card top = _foundations[i].Count > 0 ? _foundations[i].Last() : null;
                GUI.Box(fRect, top == null ? "A" : "");
                if (top != null) DrawCard(fRect, top, null);

                if (GUI.Button(fRect, "", GUIStyle.none) && _selectedCard != null) TryMoveToFoundation(i);
            }

            for (int i = 0; i < 7; i++)
            {
                float x = 10 + i * (cw + gap);
                float y = tabY;

                if (_tableau[i].Count == 0)
                {
                    Rect empty = new Rect(x, y, cw, ch);
                    GUI.Box(empty, "");
                    if (GUI.Button(empty, "", GUIStyle.none) && _selectedCard != null) TryMoveToTableau(i);
                }

                for (int j = 0; j < _tableau[i].Count; j++)
                {
                    Card c = _tableau[i][j];
                    Rect cRect = new Rect(x, y, cw, ch);

                    if (!c.FaceUp)
                    {
                        GUI.Box(cRect, "", _styleCard);
                        GUI.DrawTexture(new Rect(cRect.x + 3, cRect.y + 3, cw - 6, ch - 6), _texXPBlue);
                        if (j == _tableau[i].Count - 1) c.FaceUp = true;
                    }
                    else
                    {
                        DrawCard(cRect, c, () =>
                        {
                            if (_selectedCard == null) { _selectedCard = c; _selectedSourceType = 0; _selectedSourceIndex = i; }
                            else TryMoveToTableau(i);
                        });
                    }
                    y += 25;
                }
            }

            if (_selectedCard != null)
            {
                Vector2 m = Event.current.mousePosition;
                Rect dragRect = new Rect(m.x - 30, m.y - 40, cw, ch);
                DrawCard(dragRect, _selectedCard, null);
            }

            GUI.EndGroup();
        }

        void DrawCard(Rect r, Card c, Action onClick)
        {
            Color old = GUI.backgroundColor;
            if (_selectedCard == c) GUI.backgroundColor = Color.yellow;
            if (GUI.Button(r, "", _styleCard)) onClick?.Invoke();
            GUI.backgroundColor = old;

            GUIStyle s = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            s.normal.textColor = c.GetColor();
            GUI.Label(new Rect(r.x + 5, r.y + 5, 50, 30), c.GetDisplay(), s);
        }

        void TryMoveToFoundation(int i)
        {
            if (_selectedCard == null) return;
            List<Card> pile = _foundations[i];

            bool valid = false;
            if (pile.Count == 0) valid = (_selectedCard.Rank == 1);
            else
            {
                Card top = pile.Last();
                valid = (_selectedCard.Suit == top.Suit && _selectedCard.Rank == top.Rank + 1);
            }

            if (valid)
            {
                RemoveFromSource();
                pile.Add(_selectedCard);
                _currentSouls++; _soulCount.Value = _currentSouls;
            }
            _selectedCard = null;
        }

        void TryMoveToTableau(int i)
        {
            if (_selectedCard == null) return;
            if (_selectedSourceType == 0 && _selectedSourceIndex == i) { _selectedCard = null; return; }

            List<Card> pile = _tableau[i];
            bool valid = false;

            if (pile.Count == 0)
            {
                valid = (_selectedCard.Rank == 13);
            }
            else
            {
                Card top = pile.Last();
                bool cardRed = (_selectedCard.Suit == 0 || _selectedCard.Suit == 1);
                bool topRed = (top.Suit == 0 || top.Suit == 1);

                if (cardRed != topRed && _selectedCard.Rank == top.Rank - 1) valid = true;
            }

            if (valid)
            {
                if (_selectedSourceType == 0)
                {
                    var src = _tableau[_selectedSourceIndex];
                    int idx = src.IndexOf(_selectedCard);
                    var moving = src.GetRange(idx, src.Count - idx);
                    src.RemoveRange(idx, moving.Count);
                    pile.AddRange(moving);
                }
                else
                {
                    RemoveFromSource();
                    pile.Add(_selectedCard);
                }
            }
            _selectedCard = null;
        }

        void RemoveFromSource()
        {
            if (_selectedSourceType == 1) _waste.Remove(_selectedCard);
            else if (_selectedSourceType == 0) _tableau[_selectedSourceIndex].Remove(_selectedCard);
        }
    }
}

