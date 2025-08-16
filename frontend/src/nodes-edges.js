export const initialNodes = [
  {
    id: "1",
    type: "circularNode",
    data: { label: "|" },
    position: { x: 0, y: 0 },
  },
  {
    id: "2",
    type: "circularNode",
    data: { label: "0" },
    position: { x: 0, y: 100 },
  },
  {
    id: "3",
    type: "circularNode",
    data: { label: "|" },
    position: { x: 0, y: 200 },
  },
  {
    id: "4",
    type: "circularNode",
    data: { label: "*" },
    position: { x: 0, y: 300 },
  },
  {
    id: "5",
    type: "circularNode",
    data: { label: "a" },
    position: { x: 0, y: 400 },
  },
  {
    id: "6",
    type: "circularNode",
    data: { label: "*" },
    position: { x: 0, y: 500 },
  },
  {
    id: "7",
    type: "circularNode",
    data: { label: "b" },
    position: { x: 200, y: 100 },
  },
];

export const initialEdges = [
  { id: "1-2", source: "1", target: "2", animated: false },
  { id: "1-3", source: "1", target: "3", animated: false },
  { id: "3-4", source: "3", target: "4", animated: false },
  { id: "3-6", source: "3", target: "6", animated: false },
  { id: "4-5", source: "4", target: "5", animated: false },
  { id: "6-7", source: "6", target: "7", animated: false },
];
