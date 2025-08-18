import Dagre from "@dagrejs/dagre";
import { useCallback, useEffect, useState } from "react";
import {
  ReactFlow,
  ReactFlowProvider,
  Panel,
  Controls,
  Background,
  BackgroundVariant,
  useNodesState,
  useEdgesState,
  useReactFlow,
  useNodesInitialized,
} from "@xyflow/react";

import { useRegexFetch } from "./hooks/useRegexFetch.ts";

import { nodeTypes } from "./components/CircularNode.tsx";

import { initialNodes, initialEdges } from "./nodes-edges.js";

const getLayoutedElements = (nodes, edges, options) => {
  const dagreGraph = new Dagre.graphlib.Graph().setDefaultEdgeLabel(() => ({}));
  dagreGraph.setGraph({ rankdir: options.direction });

  edges.forEach((edge) => dagreGraph.setEdge(edge.source, edge.target));
  nodes.forEach((node) =>
    dagreGraph.setNode(node.id, {
      width: node.measured?.width ?? 0,
      height: node.measured?.height ?? 0,
    }),
  );

  Dagre.layout(dagreGraph);

  return {
    nodes: nodes.map((node) => {
      const position = dagreGraph.node(node.id);
      // We are shifting the dagre node position (anchor=center center) to the top left
      // so it matches the React Flow node anchor point (top left).
      const x = position.x - (node.measured?.width ?? 0) / 2;
      const y = position.y - (node.measured?.height ?? 0) / 2;

      return { ...node, position: { x, y } };
    }),
    edges,
  };
};

const LayoutFlow = ({
  nodes,
  setNodes,
  onNodesChange,
  edges,
  setEdges,
  onEdgesChange,
  direction,
  label,
}) => {
  const { fitView } = useReactFlow();
  const nodesInitialized = useNodesInitialized();

  const onLayout = useCallback(
    (direction) => {
      const layouted = getLayoutedElements(nodes, edges, { direction });

      setNodes([...layouted.nodes]);
      setEdges([...layouted.edges]);

      fitView();
    },
    [nodes, edges],
  );

  useEffect(() => {
    if (nodesInitialized) {
      onLayout(direction);
    }
  }, [nodesInitialized]);

  return (
    <ReactFlow
      nodes={nodes}
      edges={edges}
      nodeTypes={nodeTypes}
      onNodesChange={onNodesChange}
      onEdgesChange={onEdgesChange}
      fitView
    >
      <Controls />
      <Background variant={BackgroundVariant.Cross} />
      <Panel position="top-left">
        <button
          className="bg-amber-500 p-2 ml-4"
          onClick={() => onLayout(direction)}
        >
          Restart layout
        </button>
      </Panel>
      <Panel position="top-center">{label}</Panel>
    </ReactFlow>
  );
};

export default function () {
  const [regex, setRegex] = useState("(a?|b*)+");
  const regexResponse = useRegexFetch(regex);
  const [nodes, setNodes, onNodesChange] = useNodesState([]);
  const [edges, setEdges, onEdgesChange] = useEdgesState(initialEdges);
  const [inputValue, setInputValue] = useState("");

  const handleInputButton = () => {
    if (regex) {
      setRegex(inputValue);
    }
  };

  useEffect(() => {
    if (regexResponse) {
      setEdges(
        regexResponse.edges.map((edge) => {
          return {
            id: edge.id,
            source: edge.source,
            target: edge.target,
            animated: false,
          };
        }),
      );
      setNodes(
        regexResponse.nodes.map((node) => {
          return {
            id: node.id,
            data: {
              label: node.label,
            },
            type: "circularNode",
            position: { x: 0, y: 0 },
          };
        }),
      );
    }
  }, [regexResponse]);

  const regexTranformComponent = !regexResponse ? (
    <p> Loading ...</p>
  ) : (
    <div>
      <p>Original: {regexResponse.original}</p>
      <p>Formatted: {regexResponse.formatted}</p>
      <p>Postfix: {regexResponse.postfix}</p>
      <p>Simplified Postfix: {regexResponse.simplifiedPostfix}</p>
    </div>
  );

  return (
    <div className=" flex flex-col justify-center items-center">
      <div className="my-8 flex justify-center items-center gap-8">
        <p>Ingresar expression regular</p>
        <input
          type="text"
          value={inputValue}
          onInput={(e) => setInputValue(e.target.value)}
          placeholder="(a|b)*"
          className="border-2 border-amber-300 rounded-xl p-2"
        />
        <button
          className="rounded-xl border-2 border-purple-500 p-2"
          onClick={handleInputButton}
        >
          Enviar
        </button>
      </div>
      <h1>Regular Expression</h1>
      {regexTranformComponent}
      <div className="w-screen h-screen">
        <div className="w-4/5 h-4/5 mx-auto">
          <ReactFlowProvider>
            <LayoutFlow
              initialEdges={initialEdges}
              nodes={nodes}
              setNodes={setNodes}
              onNodesChange={onNodesChange}
              edges={edges}
              setEdges={setEdges}
              onEdgesChange={onEdgesChange}
              direction="TB"
            />
          </ReactFlowProvider>
        </div>
      </div>
      <div className="w-screen h-screen bg-blue-800"></div>
    </div>
  );
}
